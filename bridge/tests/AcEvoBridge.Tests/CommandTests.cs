using System.Collections.Concurrent;
using AcEvoBridge.Controls;
using AcEvoBridge.Telemetry;

namespace AcEvoBridge.Tests;

/// <summary>Commandes contre le jeu factice : garde-fous, confirmation, feux, maintiens. Aucune touche réelle.</summary>
public sealed partial class CommandTests : IDisposable
{
    private static readonly KeyChord Key = new("test", new KeyCode(1), []);

    private readonly DemoSource _game = new();
    private readonly RecordingControls _controls;
    private readonly CommandProcessor _processor;
    private readonly HashSet<string> _withoutKey = [];
    private readonly ConcurrentQueue<string> _log = new();
    private readonly AssignMode _assign;
    private long _clock;
    private bool _enabled = true;
    private int _nextId;

    public CommandTests()
    {
        _controls = new RecordingControls(_game);
        _assign = new AssignMode(_ => { }, () => _clock);
        _processor = new CommandProcessor(
            _game.Read, _controls, (c, a) => _withoutKey.Contains(c.SlotOf(a)) ? null : Key, () => _enabled, () => 20, _log.Enqueue,
            new CommandTimings { ConfirmMs = 150, LightsProbeMs = 80, StaleMs = 400 }, _assign);
    }

    public void Dispose()
    {
        _processor.Dispose();
        Assert.Equal(_controls.Downs, _controls.Ups); // Rien ne reste jamais enfoncé.
    }

    [Fact]
    public void Un_reglage_est_confirme_par_relecture()
    {
        var result = Send("tc", "increase");
        Assert.Equal((Outcome.Confirmed, 6.0, 7.0), (result.Outcome, result.Previous, result.Value));
        Assert.Equal(1, _controls.Downs);
    }

    [Fact]
    public void En_demo_le_nom_du_mode_de_performance_suit_la_valeur()
    {
        _game.SelectCar("sf25");
        Assert.Equal("PUSH", _game.Read().PerformanceModeName); // 0 : le mode le plus offensif, comme dans le jeu.
        var result = Send("performanceMode", "increase");
        Assert.Equal((Outcome.Confirmed, 0.0, 1.0), (result.Outcome, result.Previous, result.Value));
        Assert.Equal(DemoSource.Sf25ModeNames[1], _game.Read().PerformanceModeName);
        Assert.EndsWith($"[{DemoSource.Sf25ModeNames[1]}]", _log.Last()); // Le journal note le nom avec la valeur.
        Send("performanceMode", "decrease");
        Assert.Equal("PUSH", _game.Read().PerformanceModeName);
        _game.SelectCar("gt3cup");
        Assert.Null(_game.Read().PerformanceModeName);
    }

    [Theory]
    [InlineData("964", "abs", "increase", "fixed")]
    [InlineData("964", "tc", "increase", "absent")]
    [InlineData("sf25", "lights", "next", "absent")]
    [InlineData("gt3cup", "ersOvertake", "press", "absent")]
    [InlineData("gt3cup", "starter", "press", "engineRunning")]
    [InlineData("964", "starter", "press", "ignitionOff")]
    [InlineData("gt3cup", "klaxon", "pulse", "unknownControl")]
    [InlineData("gt3cup", "tc", "toggle", "unsupportedAction")]
    [InlineData("gt3cup", "flash", "release", "notPressed")]
    [InlineData("gt3cup", "wipers", "decrease", "atLimit")]
    public void Refus_selon_la_voiture(string car, string control, string action, string reason)
    {
        _game.SelectCar(car);
        AssertRejected(reason, control, action);
    }

    [Theory]
    [InlineData("Closed", "gameClosed")]
    [InlineData("Unsupported", "unsupportedVersion")]
    [InlineData("Menu", "notDriving")]
    [InlineData("Paused", "notDriving")]
    [InlineData("Replay", "notDriving")]
    [InlineData("Spectator", "notDriving")]
    public void Refus_selon_le_jeu(string status, string reason)
    {
        _game.Status = Enum.Parse<GameStatus>(status);
        AssertRejected(reason, "tc", "increase");
        AssertRejected(reason, "lookLeft", "press");
    }

    [Fact]
    public void Refus_hors_premier_plan_commandes_coupees_et_sans_touche()
    {
        _withoutKey.Add("tc+");
        AssertRejected("noKey", "tc", "increase");
        _enabled = false;
        AssertRejected("commandsDisabled", "tc", "decrease");
        _game.IsGameForeground = false;
        AssertRejected("gameNotForeground", "tc", "decrease");
    }

    [Theory]
    [InlineData("964", "ignition")]
    [InlineData("sf25", "pitLimiter")]
    public void Contact_et_limiteur_ne_sont_pas_filtres(string car, string control)
    {
        _game.SelectCar(car);
        Assert.Equal(Outcome.Confirmed, Send(control, "toggle").Outcome);
    }

    /// <summary>Le jeu annonce le dépassement « non modifiable » à tort, et ne le garde que tant que la touche est tenue.</summary>
    [Fact]
    public void Le_depassement_ERS_dure_autant_que_l_appui()
    {
        _game.SelectCar("sf25");
        Send("ersOvertake", "press");
        Assert.Equal(1, _game.Read().Readings["is_ers_overtake_mode_on"].Value);
        Send("ersOvertake", "release");
        Assert.Equal(0, _game.Read().Readings["is_ers_overtake_mode_on"].Value);
    }

    [Fact]
    public void Une_borne_atteinte_n_envoie_rien()
    {
        for (var i = 0; i < 6; i++)
        {
            Assert.Equal(Outcome.Confirmed, Send("tc", "increase").Outcome);
        }

        AssertRejected("atLimit", "tc", "increase", downs: 6);
    }

    [Fact]
    public void Trois_appuis_rapides_donnent_trois_pas_dans_l_ordre()
    {
        var results = new BlockingCollection<CommandResult>();
        for (var i = 0; i < 3; i++)
        {
            _processor.Submit(new CommandRequest(1, $"r{i}", "tc", "increase"), results.Add);
        }

        var received = Enumerable.Range(0, 3).Select(_ => Take(results)).ToList();
        Assert.Equal(["r0", "r1", "r2"], received.Select(r => r.Id));
        Assert.Equal([7.0, 8.0, 9.0], received.Select(r => (double)r.Value!));
    }

    [Fact]
    public void File_pleine_ou_attente_trop_longue_donne_busy()
    {
        _controls.Ignore = true; // Chaque commande attend alors sa confirmation jusqu'au bout.
        var results = new BlockingCollection<CommandResult>();
        for (var i = 0; i < 15; i++)
        {
            _processor.Submit(new CommandRequest(1, $"r{i}", "tc", "increase"), results.Add);
        }

        var received = Enumerable.Range(0, 15).Select(_ => Take(results)).ToList();
        Assert.Contains(received, r => r.Outcome == Outcome.NoEffect);
        Assert.Contains(received, r => r.Reason == "busy");
        Assert.True(_controls.Downs < 6);
    }

    [Fact]
    public void Sans_changement_ou_dans_l_autre_sens()
    {
        _controls.Ignore = true;
        Assert.Equal((Outcome.NoEffect, null), Short(Send("tc", "increase")));
        _controls.Ignore = false;
        _controls.Invert = true;
        Assert.Equal((Outcome.NoEffect, "oppositeDirection"), Short(Send("tc", "increase")));
    }

    [Fact]
    public void Une_camera_est_envoyee_sans_etre_confirmee() => Assert.Equal((Outcome.Sent, null), Short(Send("cameraTrack", "pulse")));

    /// <summary>Relevés du 2026-12-20 : 0 à 1 sur la Honda NSX-R 92R, 0 à 0 sur l'Abarth 695 et la SF25.</summary>
    [Theory]
    [InlineData(0, 1, "Adjustable", false)]
    [InlineData(1, 1, "Adjustable", true)]
    [InlineData(0, 0, "Absent", null)]
    public void Les_phares_retractables_suivent_leur_position(double value, double max, string availability, bool? raised)
    {
        var frame = _game.Read();
        frame = frame with { Readings = new Dictionary<string, Reading>(frame.Readings) { ["are_headlights_visible"] = new(value, 0, max) } };
        var state = Capabilities.StateOf(Catalog.Find("retractableLights")!, frame);
        Assert.Equal((availability, (object?)raised), (state.Availability.ToString(), state.Value));
    }

    // ------------------------------------------------------------ feux

    [Fact]
    public void Les_feux_font_le_tour_hors_ligne_meme_si_le_jeu_ne_boucle_pas()
    {
        Assert.Equal([1.0, 2.0, 0.0, 1.0], Enumerable.Range(0, 4).Select(_ => (double)Send("lights", "next").Value!));
        Assert.Equal(1 + 1 + 3 + 1, _controls.Downs); // Au maximum : un « + » sans effet, puis deux « - ».
    }

    [Theory]
    [InlineData(true, false)]
    [InlineData(false, true)]
    public void Au_maximum_des_feux_pas_de_retour_en_ligne_ni_sans_touche_moins(bool online, bool withoutKey)
    {
        Send("lights", "next");
        Send("lights", "next");
        _game.Online = online;
        if (withoutKey)
        {
            _withoutKey.Add("lights-");
        }

        var result = Send("lights", "next");
        Assert.Equal((Outcome.NoEffect, 2.0), (result.Outcome, result.Value));
        Assert.Equal(3, _controls.Downs); // Une seule frappe pour ce dernier appui.
    }

    [Fact]
    public void Si_le_jeu_boucle_les_feux_n_utilisent_pas_moins()
    {
        Send("lights", "next");
        Send("lights", "next");
        _controls.WrapLights = true;
        var result = Send("lights", "next");
        Assert.Equal((Outcome.Confirmed, 0.0), (result.Outcome, result.Value));
        Assert.DoesNotContain("decrease", _controls.Actions);
    }

    // ------------------------------------------------------------ maintiens

    [Fact]
    public void Un_maintien_dure_jusqu_au_relachement_et_se_confirme()
    {
        Assert.Equal(Outcome.Sent, Send("flash", "press").Outcome);
        Assert.Equal((1, 0), (_controls.Downs, _controls.Ups));
        _processor.Tick();
        var released = Send("flash", "release");
        Assert.Equal((Outcome.Confirmed, false), (released.Outcome, released.Value));
        Assert.Equal((1, 1), (_controls.Downs, _controls.Ups));
        AssertRejected("notPressed", "flash", "release", downs: 1);
    }

    [Fact]
    public void Le_demarreur_lance_le_moteur()
    {
        _game.SelectCar("964");
        Send("ignition", "toggle");
        Send("starter", "press");
        var result = Send("starter", "release");
        Assert.Equal((Outcome.Confirmed, true), (result.Outcome, result.Value));
    }

    [Fact]
    public void Un_maintien_est_relache_si_le_client_part()
    {
        Send("lookLeft", "press");
        _processor.ClientGone(2);
        Assert.Equal(0, _controls.Ups);
        _processor.ClientGone(1);
        Assert.Equal(1, _controls.Ups);
    }

    [Theory]
    [InlineData("foreground")]
    [InlineData("paused")]
    [InlineData("otherCommand")]
    [InlineData("stop")]
    public void Un_maintien_est_relache_quand_la_situation_change(string cause)
    {
        Send("lookLeft", "press");
        switch (cause)
        {
            case "foreground": _game.IsGameForeground = false; _processor.Tick(); break;
            case "paused": _game.Status = GameStatus.Paused; _processor.Tick(); break;
            case "otherCommand": Send("tc", "increase"); break;
            case "stop": _processor.Stop(); break;
        }

        Assert.Equal(_controls.Downs, _controls.Ups);
        Assert.Equal(Outcome.Sent, Send("lookLeft", "release").Outcome); // Le client reçoit quand même sa réponse.
        Assert.Equal(_controls.Downs, _controls.Ups);
    }

    [Fact]
    public void Apres_l_arret_plus_rien_n_est_envoye()
    {
        _processor.Stop();
        AssertRejected("commandsDisabled", "tc", "increase");
        AssertRejected("commandsDisabled", "lookLeft", "press");
    }

    [Fact]
    public void Une_erreur_d_envoi_est_signalee()
    {
        _controls.Fail = true;
        Assert.Equal((Outcome.Rejected, "sendFailed"), Short(Send("tc", "increase")));
        Assert.Equal((Outcome.Rejected, "sendFailed"), Short(Send("lookLeft", "press")));
    }

    // ------------------------------------------------------------ outils

    private static (Outcome, string?) Short(CommandResult result) => (result.Outcome, result.Reason);

    private void AssertRejected(string reason, string control, string action, int downs = 0)
    {
        Assert.Equal((Outcome.Rejected, reason), Short(Send(control, action)));
        Assert.Equal(downs, _controls.Downs);
    }

    private CommandResult Send(string control, string action)
    {
        var results = new BlockingCollection<CommandResult>();
        _processor.Submit(new CommandRequest(1, $"c{_nextId++}", control, action), results.Add);
        return Take(results);
    }

    private static CommandResult Take(BlockingCollection<CommandResult> results)
    {
        Assert.True(results.TryTake(out var result, TimeSpan.FromSeconds(5)), "Pas de réponse à la commande.");
        return result;
    }

    /// <summary>Compte les appuis, et peut imiter un jeu qui ignore, inverse ou boucle.</summary>
    private sealed class RecordingControls(DemoSource game) : IGameControls
    {
        private int _downs;
        private int _ups;

        public int Downs => _downs;
        public int Ups => _ups;
        public ConcurrentQueue<string> Actions { get; } = new();
        public bool Ignore { get; set; }
        public bool Invert { get; set; }
        public bool WrapLights { get; set; }
        public bool Fail { get; set; }
        public bool StepTwice { get; set; }

        /// <summary>Appelé après chaque appui, avec leur nombre : pour changer la situation entre deux pas.</summary>
        public Action<int>? After { get; set; }

        public bool IsGameForeground => game.IsGameForeground;

        public void Down(ControlDef control, string action, KeyChord chord)
        {
            if (Fail)
            {
                throw new InvalidOperationException("refusé");
            }

            Interlocked.Increment(ref _downs);
            Actions.Enqueue(action);
            if (Ignore)
            {
                return;
            }

            if (WrapLights)
            {
                game.Down(control, "decrease", chord);
                game.Down(control, "decrease", chord);
                return;
            }

            if (StepTwice)
            {
                game.Down(control, action, chord);
            }

            game.Down(control, Invert ? "decrease" : action, chord);
        }

        public void Up(ControlDef control, string action, KeyChord chord)
        {
            game.Up(control, action, chord);
            var ups = Interlocked.Increment(ref _ups);
            After?.Invoke(ups);
        }
    }
}
