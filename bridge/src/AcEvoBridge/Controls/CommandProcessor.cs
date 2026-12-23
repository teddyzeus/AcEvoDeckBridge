using System.Collections.Concurrent;
using AcEvoBridge.Telemetry;

namespace AcEvoBridge.Controls;

internal enum Outcome
{
    Confirmed,
    NoEffect,
    Sent,
    Rejected,

    /// <summary>Valeur cible : des pas ont été envoyés, puis arrêt avant la cible.</summary>
    Stopped,
}

internal sealed record CommandRequest(long Client, string Id, string Control, string Action, double? Target = null);

internal sealed record CommandResult(
    string Id, string Control, string Action, Outcome Outcome, string? Reason, object? Previous, object? Value, string Message);

/// <summary>Délais des commandes. Les valeurs par défaut sont celles des spécifications ; les tests les raccourcissent.</summary>
internal sealed record CommandTimings
{
    /// <summary>Attente de la relecture après une frappe.</summary>
    public int ConfirmMs { get; init; } = 1000;

    /// <summary>Attente plus courte au maximum des feux, avant d'essayer « - ».</summary>
    public int LightsProbeMs { get; init; } = 500;

    /// <summary>Une commande qui attend plus longtemps est abandonnée.</summary>
    public int StaleMs { get; init; } = 1000;
}

/// <summary>
/// Valide, envoie et confirme les commandes. Rien n'est envoyé sans une demande d'un client.
/// </summary>
internal sealed class CommandProcessor : IDisposable
{
    private const int MaxQueued = 8;
    private const int PollMs = 10;

    /// <summary>Après un maintien, temps de relire l'état touche relâchée (deux lectures du jeu).</summary>
    private const int SettleMs = 60;
    private const double Epsilon = 1e-6;

    /// <summary>Tolérance des comparaisons d'une valeur cible : la répartition est une fraction relue en flottant.</summary>
    internal const double TargetTolerance = 1e-4;

    private readonly Func<GameFrame> _frame;
    private readonly IGameControls _controls;
    private readonly Func<ControlDef, string, KeyChord?> _keyFor;
    private readonly Func<bool> _enabled;
    private readonly Func<int> _tapMs;
    private readonly CommandTimings _timings;
    private readonly Action<string> _log;
    private readonly AssignMode? _assign;
    private readonly BlockingCollection<Queued> _queue = new(MaxQueued);
    private readonly Thread _worker;

    /// <summary>Protège tout ce qui touche au clavier, et les maintiens.</summary>
    private readonly object _keyboard = new();
    private readonly Dictionary<(long Client, string Control), Hold> _holds = [];
    private Hold? _down;
    private volatile bool _stopped;

    /// <summary>Dernière valeur cible demandée et pas encore finie ; protégée par <see cref="_targets"/>.</summary>
    private readonly object _targets = new();
    private TargetRun? _run;

    /// <param name="Run">Valeur cible, sinon null.</param>
    /// <param name="Assign">Frappe pour le menu du jeu, demandée pendant l'assistant d'assignation.</param>
    private sealed record Queued(CommandRequest Request, ControlDef Control, Action<CommandResult> Reply, long At, TargetRun? Run, bool Assign);

    private sealed class TargetRun(long client, ControlDef control, double target)
    {
        public long Client { get; } = client;
        public string Control { get; } = control.Id;
        public ControlDef Def { get; } = control;
        public double Target { get; } = target;

        /// <summary>Non null : plus aucun pas.</summary>
        public volatile string? StopReason;

        // La suite n'est touchée que par le thread des commandes.
        public string? Car;
        public double? Expected;
        public double? StepSize;
        public int Steps;
    }

    private sealed class Hold(ControlDef control, KeyChord chord, ControlState before)
    {
        public ControlDef Control { get; } = control;
        public KeyChord Chord { get; } = chord;
        public ControlState Before { get; } = before;
        public long PressedAt { get; } = Environment.TickCount64;
        public volatile bool Changed;
    }

    public CommandProcessor(
        Func<GameFrame> frame, IGameControls controls, Func<ControlDef, string, KeyChord?> keyFor, Func<bool> enabled,
        Func<int> tapMs, Action<string> log, CommandTimings? timings = null, AssignMode? assign = null)
    {
        _frame = frame;
        _controls = controls;
        _keyFor = keyFor;
        _enabled = enabled;
        _tapMs = tapMs;
        _log = log;
        _assign = assign;
        _timings = timings ?? new CommandTimings();
        _worker = new Thread(Work) { IsBackground = true, Name = "Commandes" };
        _worker.Start();
    }

    /// <summary>Dernier refus ou échec, pour l'icône du bridge.</summary>
    public ProblemNote? LastProblem { get; private set; }

    /// <summary>Reçoit une commande. La réponse est donnée une seule fois, éventuellement depuis un autre thread.</summary>
    public void Submit(CommandRequest request, Action<CommandResult> reply)
    {
        var control = Catalog.Find(request.Control);
        var allowed = control is not null && (request.Action == Actions.Set
            ? control.AllowsTarget && request.Target is not null
            : Actions.Of(control.Family).Contains(request.Action));
        if (control is null || !allowed)
        {
            Finish(request, reply, Outcome.Rejected, control is null ? "unknownControl" : "unsupportedAction", null, null);
            return;
        }

        TargetRun? run = null;
        if (request.Action != Actions.Release && !TryBeginPress(request, control, out run))
        {
            Reject(request, control, reply, "stopRequested");
            return;
        }

        var assign = request.Action is not (Actions.Release or Actions.Set) && IsInMenus(_frame()) && _assign is { IsActive: true };
        switch (request.Action)
        {
            case Actions.Press when !assign:
                Press(request, control, reply);
                break;
            case Actions.Release:
                Release(request, control, reply);
                break;
            default:
                var added = false;
                try
                {
                    added = _queue.TryAdd(new Queued(request, control, reply, Environment.TickCount64, run, assign));
                }
                catch (InvalidOperationException)
                {
                    // Bridge en cours d'arrêt.
                }

                if (!added)
                {
                    EndRun(run);
                    Reject(request, control, reply, "busy");
                }

                break;
        }
    }

    /// <summary>
    /// Tout nouvel appui arrête la valeur cible en cours. Renvoie false si c'est le même appui « valeur cible » :
    /// il sert alors seulement à arrêter.
    /// </summary>
    private bool TryBeginPress(CommandRequest request, ControlDef control, out TargetRun? run)
    {
        lock (_targets)
        {
            var current = _run;
            _run = run = null;
            if (current is not null)
            {
                current.StopReason ??= "superseded";
                if (request.Action == Actions.Set && current.Control == control.Id && current.Target == request.Target)
                {
                    return false;
                }
            }

            if (request.Action == Actions.Set)
            {
                _run = run = new TargetRun(request.Client, control, request.Target!.Value);
            }

            return true;
        }
    }

    private void EndRun(TargetRun? run)
    {
        lock (_targets)
        {
            if (_run == run)
            {
                _run = null;
            }
        }
    }

    /// <summary>Surveille le maintien en cours ; appelé à chaque lecture du jeu.</summary>
    public void Tick()
    {
        // Verrou pris = une frappe est en cours, et elle a déjà mis fin au maintien.
        if (!Monitor.TryEnter(_keyboard))
        {
            return;
        }

        try
        {
            if (_down is not { } hold)
            {
                return;
            }

            var frame = _frame();
            hold.Changed |= HasChanged(hold.Before, Capabilities.StateOf(hold.Control, frame));

            var why = Environment.TickCount64 - hold.PressedAt >= hold.Control.MaxHoldMs ? ConsoleText.Current.MaxHoldReached
                : frame.Status != GameStatus.Driving ? ConsoleText.Current.DrivingEnded
                : !_controls.IsGameForeground ? ConsoleText.Current.NoLongerForeground
                : null;
            if (why is not null)
            {
                EndHold(why);
            }
        }
        finally
        {
            Monitor.Exit(_keyboard);
        }
    }

    /// <summary>Un client est parti : ses maintiens sont relâchés, sa valeur cible s'arrête.</summary>
    public void ClientGone(long client)
    {
        lock (_targets)
        {
            if (_run?.Client == client)
            {
                _run.StopReason ??= "clientGone";
            }
        }

        lock (_keyboard)
        {
            foreach (var (key, hold) in _holds.Where(h => h.Key.Client == client).ToList())
            {
                _holds.Remove(key);
                if (hold == _down)
                {
                    EndHold(ConsoleText.Current.ClientGone);
                }
            }
        }
    }

    /// <summary>Arrête tout : plus rien n'est envoyé, et plus rien ne reste enfoncé. Peut être appelé plusieurs fois.</summary>
    public void Stop()
    {
        _stopped = true;
        lock (_keyboard)
        {
            EndHold(ConsoleText.Current.BridgeStopping);
        }
    }

    public void Dispose()
    {
        Stop();
        _queue.CompleteAdding();
        _worker.Join(TimeSpan.FromSeconds(3));
    }

    // ------------------------------------------------------------ garde-fous

    /// <summary>Raison de ne pas envoyer, dans un ordre fixe ; null si tout permet l'envoi.</summary>
    private string? Guard(ControlDef control, string action, GameFrame frame, ControlState state, KeyChord? chord, TargetRun? run = null)
    {
        if (GameGuard(frame) is { } situation)
        {
            return situation;
        }

        if (state.Availability is Availability.Absent or Availability.Fixed)
        {
            return state.Availability == Availability.Absent ? "absent" : "fixed";
        }

        if (run is not null && TargetGuard(run, frame, state) is { } target)
        {
            return target;
        }

        if (control.Id == "starter" && frame.Telemetry is { } telemetry && (!telemetry.Ignition || telemetry.EngineRunning))
        {
            return telemetry.Ignition ? "engineRunning" : "ignitionOff";
        }

        if (chord is null)
        {
            return "noKey";
        }

        var atLimit = action switch
        {
            Actions.Increase => state.Number >= state.Max - Epsilon,
            Actions.Decrease => state.Number <= state.Min + Epsilon,
            _ => false,
        };
        return atLimit ? "atLimit" : null;
    }

    /// <summary>Refus qui ne dépendent que du jeu et de l'interrupteur général ; null si un envoi est permis.</summary>
    private string? GameGuard(GameFrame frame)
    {
        if (frame.Status != GameStatus.Driving)
        {
            return frame.Status switch
            {
                GameStatus.Closed => "gameClosed",
                GameStatus.Unsupported => "unsupportedVersion",
                _ => "notDriving",
            };
        }

        return SendGuard();
    }

    private string? SendGuard() =>
        !_controls.IsGameForeground ? "gameNotForeground" : _stopped || !_enabled() ? "commandsDisabled" : null;

    /// <summary>Refus et arrêts propres à la valeur cible, revérifiés avant chaque pas.</summary>
    private static string? TargetGuard(TargetRun run, GameFrame frame, ControlState state)
    {
        if (run.StopReason is { } stop)
        {
            return stop;
        }

        if (frame.Online != false)
        {
            return "offlineOnly";
        }

        run.Car ??= frame.Car?.Model;
        if (run.Car != frame.Car?.Model)
        {
            return "carChanged";
        }

        if (run.Expected is { } expected && !Same(state.Number, expected))
        {
            return "externalChange";
        }

        if (state.Number is null || state.Min is null || state.Max is null
            || run.Target < state.Min - TargetTolerance || run.Target > state.Max + TargetTolerance
            || (!run.Def.FractionalTarget && run.Target != Math.Floor(run.Target)))
        {
            return "outOfRange";
        }

        return Near(state.Number, run.Target) ? "atTarget" : null;
    }

    private static bool Same(double? a, double? b) => a is { } x && b is { } y && Math.Abs(x - y) <= Epsilon;

    /// <summary>Égalité d'une valeur cible, avec la tolérance des fractions.</summary>
    private static bool Near(double? a, double? b) => a is { } x && b is { } y && Math.Abs(x - y) <= TargetTolerance;

    // ------------------------------------------------------------ appuis brefs

    private void Work()
    {
        foreach (var item in _queue.GetConsumingEnumerable())
        {
            try
            {
                if (Environment.TickCount64 - item.At > _timings.StaleMs)
                {
                    Reject(item.Request, item.Control, item.Reply, "busy");
                }
                else if (item.Assign)
                {
                    SendToMenu(item.Request, item.Control, item.Reply);
                }
                else if (item.Run is not null)
                {
                    GoToTarget(item.Run, item.Request, item.Control, item.Reply);
                }
                else
                {
                    Execute(item.Request, item.Control, item.Reply);
                }
            }
            catch (Exception exception)
            {
                _log(ConsoleText.Current.CommandError(item.Control.Id, exception.Message));
                Reject(item.Request, item.Control, item.Reply, "sendFailed");
            }
            finally
            {
                EndRun(item.Run);
            }
        }
    }

    private void Execute(CommandRequest request, ControlDef control, Action<CommandResult> reply)
    {
        if (!TryTap(control, request.Action, out var before, out var reason))
        {
            Finish(request, reply, Outcome.Rejected, reason, before.Value, before.Value);
            return;
        }

        if (before.Number is null)
        {
            Finish(request, reply, Outcome.Sent, null, null, null);
            return;
        }

        var wrapping = request.Action == Actions.Next && before.Number >= before.Max - Epsilon;
        var after = WaitForChange(control, before, wrapping ? _timings.LightsProbeMs : _timings.ConfirmMs);
        if (wrapping && !HasChanged(before, after))
        {
            after = BackToZero(control, after);
        }

        if (!HasChanged(before, after))
        {
            Finish(request, reply, Outcome.NoEffect, null, before.Value, after.Value);
            return;
        }

        var opposite = request.Action == Actions.Increase && after.Number < before.Number
            || request.Action == Actions.Decrease && after.Number > before.Number;
        Finish(request, reply, opposite ? Outcome.NoEffect : Outcome.Confirmed, opposite ? "oppositeDirection" : null, before.Value, after.Value);
    }

    /// <summary>Valeur cible : un pas, sa relecture, puis le suivant. Le moindre imprévu arrête tout.</summary>
    private void GoToTarget(TargetRun run, CommandRequest request, ControlDef control, Action<CommandResult> answer)
    {
        // La cible est oubliée avant la réponse : le même appui, refait dès la réponse, relance la cible au lieu de l'arrêter.
        Action<CommandResult> reply = result =>
        {
            EndRun(run);
            answer(result);
        };
        ControlState? first = null;
        string? reason;
        while (true)
        {
            bool tapped;
            ControlState before;
            try
            {
                tapped = TryTap(control, state => run.Target < state.Number - TargetTolerance ? Actions.Decrease : Actions.Increase, run, out before, out reason);
            }
            catch (Exception exception) when (run.Steps > 0)
            {
                _log(ConsoleText.Current.CommandError(control.Id, exception.Message));
                reason = "sendFailed";
                break;
            }

            first ??= before;
            if (!tapped)
            {
                break;
            }

            run.Steps++;
            var after = WaitForChange(control, before, _timings.ConfirmMs);
            var changed = HasChanged(before, after);
            if (changed)
            {
                // Laisser la valeur se poser : un geste au volant au même instant se voit ici.
                Thread.Sleep(SettleMs);
            }

            var frame = _frame();
            var settled = Capabilities.StateOf(control, frame);
            if (changed && run.Car == frame.Car?.Model && Near(after.Number, run.Target) && Near(settled.Number, run.Target))
            {
                Finish(request, reply, Outcome.Confirmed, null, first.Value, settled.Value);
                return;
            }

            if (GameGuard(frame) is { } situation)
            {
                reason = situation;
                break;
            }

            if (run.Car != frame.Car?.Model)
            {
                reason = "carChanged";
                break;
            }

            var up = run.Target > before.Number;
            if (!changed || (after.Number > before.Number) != up)
            {
                Finish(request, reply, Outcome.NoEffect, changed ? "oppositeDirection" : null, first.Value, settled.Value);
                return;
            }

            var step = Math.Abs(after.Number!.Value - before.Number!.Value);
            if (!Same(settled.Number, after.Number))
            {
                reason = "externalChange";
                break;
            }

            // Tous les pas d'un réglage ont la même taille : une autre taille vient du volant.
            var overshoot = up ? after.Number > run.Target + TargetTolerance : after.Number < run.Target - TargetTolerance;
            reason = run.StepSize is { } usual && !Near(usual, step) ? "externalChange"
                : overshoot ? "overshoot"
                : run.Steps >= control.MaxTargetSteps ? "stepLimit"
                : null;
            if (reason is not null)
            {
                break;
            }

            run.StepSize = step;
            run.Expected = after.Number;
        }

        var value = Capabilities.StateOf(control, _frame()).Value;
        Finish(request, reply, run.Steps == 0 ? Outcome.Rejected : Outcome.Stopped, reason, first?.Value, value);
    }

    /// <summary>Assistant d'assignation : une frappe pour le menu du jeu. La voiture et les bornes ne comptent pas.</summary>
    private void SendToMenu(CommandRequest request, ControlDef control, Action<CommandResult> reply)
    {
        var chord = _keyFor(control, request.Action);
        string? reason;
        lock (_keyboard)
        {
            var frame = _frame();
            reason = _assign is not { IsActive: true } ? "notDriving"
                : !IsInMenus(frame) ? GameGuard(frame) ?? "busy" // Retour en piste pendant l'attente : la frappe n'était pas pour la voiture.
                : SendGuard() ?? (chord is null ? "noKey" : null);
            if (reason is null)
            {
                EndHold(ConsoleText.Current.OtherCommand);
                Tap(control, request.Action, chord!);
            }
        }

        Finish(request, reply, reason is null ? Outcome.Sent : Outcome.Rejected, reason, null, null);
    }

    /// <summary>Situations où le menu Contrôles du jeu peut être ouvert.</summary>
    private static bool IsInMenus(GameFrame frame) => frame.Status is GameStatus.Menu or GameStatus.Paused or GameStatus.Replay;

    /// <summary>Feux au maximum et jeu qui ne boucle pas : retour à 0 par des « - » relus un à un, hors ligne seulement.</summary>
    private ControlState BackToZero(ControlDef control, ControlState state)
    {
        for (var step = 0; step < 10 && state.Number > Epsilon && _frame().Online == false; step++)
        {
            if (!TryTap(control, Actions.Decrease, out var before, out _))
            {
                break;
            }

            state = WaitForChange(control, before, _timings.ConfirmMs);
            if (!HasChanged(before, state))
            {
                break;
            }
        }

        return state;
    }

    /// <summary>Vérifie les garde-fous puis envoie un appui bref. La touche est relâchée quoi qu'il arrive.</summary>
    private bool TryTap(ControlDef control, string action, out ControlState before, out string? reason) =>
        TryTap(control, _ => action, null, out before, out reason);

    private bool TryTap(ControlDef control, Func<ControlState, string> actionFor, TargetRun? run, out ControlState before, out string? reason)
    {
        lock (_keyboard)
        {
            var frame = _frame();
            before = Capabilities.StateOf(control, frame);
            var action = actionFor(before);
            var chord = _keyFor(control, action);
            reason = Guard(control, action, frame, before, chord, run);
            if (reason is not null)
            {
                return false;
            }

            EndHold(ConsoleText.Current.OtherCommand);
            Tap(control, action, chord!);
            return true;
        }
    }

    /// <summary>Appui bref, garde-fous déjà vérifiés et verrou pris.</summary>
    private void Tap(ControlDef control, string action, KeyChord chord)
    {
        _controls.Down(control, action, chord);
        try
        {
            Thread.Sleep(control.TapMs ?? _tapMs());
        }
        finally
        {
            _controls.Up(control, action, chord);
        }
    }

    private ControlState WaitForChange(ControlDef control, ControlState before, int timeoutMs)
    {
        var end = Environment.TickCount64 + timeoutMs;
        while (true)
        {
            var state = Capabilities.StateOf(control, _frame());
            if (HasChanged(before, state) || Environment.TickCount64 >= end || _stopped)
            {
                return state;
            }

            Thread.Sleep(PollMs);
        }
    }

    private static bool HasChanged(ControlState before, ControlState after) =>
        before.Number is { } a && after.Number is { } b && Math.Abs(a - b) > Epsilon;

    // ------------------------------------------------------------ maintiens

    private void Press(CommandRequest request, ControlDef control, Action<CommandResult> reply)
    {
        var chord = _keyFor(control, request.Action);
        ControlState before;
        string? reason;
        lock (_keyboard)
        {
            var frame = _frame();
            before = Capabilities.StateOf(control, frame);
            reason = Guard(control, request.Action, frame, before, chord);
            if (reason is null)
            {
                EndHold(ConsoleText.Current.OtherCommand);
                try
                {
                    _controls.Down(control, request.Action, chord!);
                    _down = new Hold(control, chord!, before);
                    _holds[(request.Client, control.Id)] = _down;
                }
                catch (Exception exception)
                {
                    _log(ConsoleText.Current.KeyRefused(chord!.Label, exception.Message));
                    reason = "sendFailed";
                }
            }
        }

        Finish(request, reply, reason is null ? Outcome.Sent : Outcome.Rejected, reason, before.Value, before.Value);
    }

    private void Release(CommandRequest request, ControlDef control, Action<CommandResult> reply)
    {
        Hold? hold;
        lock (_keyboard)
        {
            _holds.Remove((request.Client, control.Id), out hold);
        }

        if (hold is null)
        {
            Reject(request, control, reply, "notPressed");
            return;
        }

        Task.Run(async () =>
        {
            // Un appui très court dure quand même le temps que le jeu le voie.
            var remaining = (control.TapMs ?? _tapMs()) - (Environment.TickCount64 - hold.PressedAt);
            if (remaining > 0)
            {
                await Task.Delay((int)remaining).ConfigureAwait(false);
            }

            lock (_keyboard)
            {
                hold.Changed |= HasChanged(hold.Before, Capabilities.StateOf(control, _frame()));
                if (_down == hold)
                {
                    EndHold(null);
                }
            }

            if (hold.Before.Number is null)
            {
                Finish(request, reply, Outcome.Sent, null, null, null);
                return;
            }

            if (hold.Changed)
            {
                await Task.Delay(SettleMs).ConfigureAwait(false);
            }

            var after = hold.Changed ? Capabilities.StateOf(control, _frame()) : WaitForChange(control, hold.Before, _timings.ConfirmMs);
            var changed = hold.Changed || HasChanged(hold.Before, after);
            Finish(request, reply, changed ? Outcome.Confirmed : Outcome.NoEffect, null, hold.Before.Value, after.Value);
        });
    }

    /// <summary>Relâche le maintien en cours, s'il y en a un. À appeler verrou pris.</summary>
    private void EndHold(string? why)
    {
        if (_down is not { } hold)
        {
            return;
        }

        _down = null;
        try
        {
            _controls.Up(hold.Control, Actions.Press, hold.Chord);
            if (why is not null)
            {
                _log(ConsoleText.Current.KeyReleased(hold.Control.Id, why));
            }
        }
        catch (Exception exception)
        {
            _log(ConsoleText.Current.KeyNotReleased(hold.Control.Id, hold.Chord.Label, exception.Message));
        }
    }

    // ------------------------------------------------------------ réponses

    private void Reject(CommandRequest request, ControlDef control, Action<CommandResult> reply, string reason)
    {
        var value = Capabilities.StateOf(control, _frame()).Value;
        Finish(request, reply, Outcome.Rejected, reason, value, value);
    }

    private void Finish(CommandRequest request, Action<CommandResult> reply, Outcome outcome, string? reason, object? previous, object? value)
    {
        // Le champ « message » du protocole reste en français ; le journal suit la langue de Windows.
        var message = $"{request.Control} : {Detail(outcome, reason, previous, value, ConsoleText.French)}";
        var line = LogLine(request, outcome, reason, previous, value, ConsoleText.Current);
        if (request.Control == "performanceMode" && _frame().PerformanceModeName is { Length: > 0 } mode)
        {
            line += $" [{mode}]"; // Nom affiché par le jeu après la commande : vérifie que nom et valeur vont ensemble.
        }

        _log(line);
        if (outcome is Outcome.Rejected or Outcome.NoEffect or Outcome.Stopped && reason is not ("notPressed" or "atTarget" or "stopRequested" or "superseded"))
        {
            LastProblem = new ProblemNote(request.Control, outcome, reason, DateTime.Now, value);
        }

        reply(new CommandResult(request.Id, request.Control, request.Action, outcome, reason, previous, value, message));
    }

    /// <summary>Ligne du journal pour une réponse à « command », dans la langue de <paramref name="text"/>.</summary>
    internal static string LogLine(CommandRequest request, Outcome outcome, string? reason, object? previous, object? value, ConsoleText text) =>
        text.Command(request.Control, request.Action, request.Target is { } target ? text.Tray.Show(target) : null, Detail(outcome, reason, previous, value, text));

    private static string Detail(Outcome outcome, string? reason, object? previous, object? value, ConsoleText text) => outcome switch
    {
        Outcome.Confirmed => Equals(previous, value) ? text.GameReacted : $"{text.Tray.Show(previous)} -> {text.Tray.Show(value)}",
        Outcome.NoEffect => reason is null ? text.KeySentNoChange : text.OtherWay(text.Tray.Show(previous), text.Tray.Show(value)),
        Outcome.Sent => text.KeySent,
        Outcome.Stopped => text.StoppedAt(text.Tray.Show(value), text.Tray.Explain(reason!)),
        _ => text.Refused(text.Tray.Explain(reason!)),
    };
}
