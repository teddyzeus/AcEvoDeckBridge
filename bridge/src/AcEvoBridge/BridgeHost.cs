using System.Collections.Concurrent;
using AcEvoBridge.Controls;
using AcEvoBridge.Protocol;
using AcEvoBridge.Server;
using AcEvoBridge.Telemetry;

namespace AcEvoBridge;

/// <summary>Assemble la source, les commandes et le serveur, et fait tourner la boucle de lecture.</summary>
internal sealed class BridgeHost : IDisposable
{
    public static readonly string AppVersion = typeof(BridgeHost).Assembly.GetName().Version!.ToString(3);

    private const int ReadMs = 25;
    private const int SendMs = 50;
    private const int HeartbeatMs = 1000;
    private const int ControlsRepeatMs = 5000;
    private const int ConfigCheckMs = 1000;

    private readonly ITelemetrySource _source;
    private readonly IGameControls _controls;
    private readonly Func<BridgeConfig> _config;
    private readonly Action? _reloadConfig;
    private readonly KeyEditor _keys;
    private readonly AssignMode _assign;

    /// <summary>En démo : emplacements choisis ou effacés par le plugin ; ils n'ont plus de touche fictive.</summary>
    private readonly ConcurrentDictionary<string, bool> _demoChosen = new();
    private readonly DemoSource? _demo;
    private readonly bool _realKeys;
    private readonly Action<string> _log;
    private readonly WsServer _server;
    private readonly CommandProcessor _commands;
    private readonly Thread _loop;
    private readonly ManualResetEventSlim _stop = new();

    /// <summary>Protège les envois : un nouveau client reçoit hello, state et controls avant toute diffusion.</summary>
    private readonly object _sending = new();
    private volatile GameFrame _frame = GameFrame.Closed;
    private volatile bool _foreground;
    private volatile bool _enabledByClients = true;
    private long _sequence;
    private string _lastState = "";
    private string _lastControls = "";
    private long _stateSentAt;
    private long _controlsSentAt;
    private string? _lastError;

    /// <param name="saveKey">Enregistre une touche choisie dans le plugin : emplacement, écriture ; renvoie la raison de l'échec, ou null.</param>
    /// <param name="demo">Jeu factice ; il sert alors aussi de source et de contrôles.</param>
    /// <param name="realKeys">En démo : ne montrer que les touches de la configuration, au lieu d'une touche fictive partout.</param>
    public BridgeHost(
        ITelemetrySource source, IGameControls controls, Func<BridgeConfig> config, Action<string> log, int port,
        Action? reloadConfig = null, DemoSource? demo = null, bool realKeys = false, CommandTimings? timings = null,
        Func<string, string, string?>? saveKey = null)
    {
        _source = source;
        _controls = controls;
        _config = config;
        _reloadConfig = reloadConfig;
        _demo = demo;
        _realKeys = realKeys;
        _log = log;
        _server = new WsServer(port, logInfo: log, logError: log);
        _server.ClientConnected += OnConnected;
        _server.ClientDisconnected += client =>
        {
            _assign!.ClientGone(client.Id);
            _commands!.ClientGone(client.Id);
        };
        _server.MessageReceived += OnMessage;
        _assign = new AssignMode(log);
        _keys = new KeyEditor(config, KeyFor, (slot, key) => SaveKey(saveKey, slot, key), log);
        _commands = new CommandProcessor(() => _frame, controls, KeyFor, CommandsEnabled, () => config().TapMs, log, timings, _assign);
        _loop = new Thread(Loop) { IsBackground = true, Name = "Lecture" };
    }

    public int Port => _server.Port;

    /// <summary>Pour l'icône près de l'horloge.</summary>
    public BridgeSummary Summary => new(
        _demo is not null, _frame.Status, _frame.Car?.Model, _foreground, CommandsEnabled(), _assign.RemainingS, _server.ClientCount, _commands.LastProblem);

    public void StopAssign() => _assign.Stop(ConsoleText.Current.FromIcon);

    /// <summary>Première lecture, puis ouverture du port. Renvoie false si le port est pris.</summary>
    public bool Start()
    {
        ReadGame();
        if (!_server.Start())
        {
            return false;
        }

        _loop.Start();
        return true;
    }

    /// <summary>Relâche toute touche et coupe les envois : à appeler en premier quand Windows ferme le programme.</summary>
    public void StopCommands() => _commands.Stop();

    public void Dispose()
    {
        StopCommands();
        _stop.Set();
        if (_loop.IsAlive)
        {
            _loop.Join(TimeSpan.FromSeconds(2));
        }

        _commands.Dispose();
        _server.Dispose();
        _source.Dispose();
    }

    private bool CommandsEnabled() => _enabledByClients && _config().CommandsEnabled;

    private KeyChord? KeyFor(ControlDef control, string action) =>
        _config().KeyFor(control, action) ?? (_demo is not null && !_realKeys && !_demoChosen.ContainsKey(control.SlotOf(action)) ? new KeyChord("démo", default, []) : null);

    private string? SaveKey(Func<string, string, string?>? save, string slot, string key)
    {
        var reason = save is null ? "saveFailed" : save(slot, key);
        if (reason is null && _demo is not null)
        {
            _demoChosen[slot] = true;
        }

        return reason;
    }

    // ------------------------------------------------------------ boucle

    private void Loop()
    {
        var nextConfigCheck = 0L;
        while (!_stop.Wait(ReadMs))
        {
            try
            {
                if (Environment.TickCount64 >= nextConfigCheck)
                {
                    nextConfigCheck = Environment.TickCount64 + ConfigCheckMs;
                    _reloadConfig?.Invoke();
                }

                ReadGame();
                _commands.Tick();
                Publish();
            }
            catch (Exception exception)
            {
                // Sans lecture fiable, plus aucune commande : l'état redevient « jeu fermé ».
                _frame = GameFrame.Closed;
                if (_lastError != exception.Message)
                {
                    _lastError = exception.Message;
                    _log(ConsoleText.Current.ReadError(exception.ToString()));
                }
            }
        }
    }

    private void ReadGame()
    {
        var frame = _source.Read();
        var foreground = _controls.IsGameForeground;
        if (frame.Status != _frame.Status || frame.Car?.Model != _frame.Car?.Model)
        {
            _log(ConsoleText.Current.Game(Describe(frame)));
        }

        _foreground = foreground;
        _frame = frame;
    }

    private static string Describe(GameFrame frame, ConsoleText? text = null)
    {
        text ??= ConsoleText.Current;
        return frame.Status switch
        {
            GameStatus.Closed => text.Closed,
            GameStatus.Unsupported => text.UnsupportedVersion(frame.SharedMemoryVersion ?? "?"),
            GameStatus.Menu => text.Menu,
            GameStatus.Replay => text.Replay,
            GameStatus.Paused => text.Paused,
            GameStatus.Spectator => text.Spectator,
            _ => text.Driving,
        } + (frame.Car is null ? "" : $", {frame.Car.Model}");
    }

    private void Publish()
    {
        lock (_sending)
        {
            var now = Environment.TickCount64;
            if (_server.ClientCount == 0 || now - _stateSentAt < SendMs)
            {
                return;
            }

            var state = StateBody();
            if (state != _lastState || now - _stateSentAt >= HeartbeatMs)
            {
                _server.Broadcast(Messages.WithSequence(state, ++_sequence));
                _lastState = state;
                _stateSentAt = now;
            }

            // Répété de temps en temps : un client arrivé entre deux diffusions ne reste pas avec un état ancien.
            var controls = Messages.Controls(_frame, KeyFor);
            if (controls != _lastControls || now - _controlsSentAt >= ControlsRepeatMs)
            {
                _server.Broadcast(controls);
                _lastControls = controls;
                _controlsSentAt = now;
            }
        }
    }

    private string StateBody() => Messages.StateBody(_frame, _foreground, CommandsEnabled(), _assign.RemainingS);

    // ------------------------------------------------------------ clients

    private void OnConnected(IWsClient client)
    {
        lock (_sending)
        {
            client.Send(Messages.Hello(AppVersion, _demo is not null));
            client.Send(Messages.WithSequence(StateBody(), ++_sequence));
            client.Send(Messages.Controls(_frame, KeyFor));
        }
    }

    private void OnMessage(IWsClient client, string text)
    {
        switch (ClientMessage.Parse(text))
        {
            case ClientMessage.Ping:
                client.Send(Messages.Pong());
                break;

            case ClientMessage.Command command:
                _commands.Submit(
                    new CommandRequest(client.Id, command.Id, command.Control, command.Action, command.Target),
                    result => client.Send(Messages.Result(result)));
                break;

            case ClientMessage.SetCommandsEnabled change:
                _enabledByClients = change.Enabled;
                _log(ConsoleText.Current.CommandsByPlugin(change.Enabled));
                SendState(client);
                break;

            case ClientMessage.SetAssignMode change:
                if (change.Enabled)
                {
                    _assign.Start(client.Id);
                }
                else
                {
                    _assign.Stop(ConsoleText.Current.FromPlugin);
                }

                SendState(client);
                break;

            case ClientMessage.SetKey request:
                client.Send(Messages.KeyResult(_keys.Apply(request)));
                break;

            case ClientMessage.Demo demo:
                OnDemo(client, demo);
                break;

            case ClientMessage.Invalid invalid:
                client.Send(Messages.Error(invalid.Id, "badRequest", invalid.Message));
                break;
        }
    }

    private void SendState(IWsClient client)
    {
        lock (_sending)
        {
            client.Send(Messages.WithSequence(StateBody(), ++_sequence));
        }
    }

    private void OnDemo(IWsClient client, ClientMessage.Demo change)
    {
        if (_demo is null)
        {
            client.Send(Messages.Error(null, "notDemo", "le bridge n'est pas en mode démo"));
            return;
        }

        if (change.Car is not null && !_demo.SelectCar(change.Car))
        {
            client.Send(Messages.Error(null, "badRequest", $"voiture de démo inconnue : {change.Car}"));
            return;
        }

        ControlDef? turned = null;
        if (change.Wheel is { } wheel)
        {
            turned = Catalog.Find(wheel.Control);
            if (turned is null || !Actions.Of(turned.Family).Contains(wheel.Action))
            {
                client.Send(Messages.Error(null, "badRequest", $"« wheel » inconnu : {wheel.Control} {wheel.Action}"));
                return;
            }
        }

        _demo.Status = change.Status ?? _demo.Status;
        _demo.IsGameForeground = change.Foreground ?? _demo.IsGameForeground;
        _demo.Online = change.Online ?? _demo.Online;
        if (turned is not null)
        {
            _demo.TurnWheel(turned, change.Wheel!.Value.Action);
        }
    }
}
