using System.Collections.Concurrent;
using AcEvoBridge.Controls;
using AcEvoBridge.Telemetry;

namespace AcEvoBridge.Tests;

/// <summary>Valeur cible et assistant d'assignation.</summary>
public sealed partial class CommandTests
{
    // ------------------------------------------------------------ valeur cible

    [Theory]
    [InlineData(4, 2, "decrease")]
    [InlineData(9, 3, "increase")]
    [InlineData(0, 6, "decrease")]
    public void La_cible_est_atteinte_pas_a_pas(int target, int steps, string action)
    {
        var result = Set("tc", target);
        Assert.Equal((Outcome.Confirmed, null, 6.0, (double)target), (result.Outcome, result.Reason, result.Previous, result.Value));
        Assert.Equal(Enumerable.Repeat(action, steps), _controls.Actions);
    }

    [Theory]
    [InlineData("gt3cup", "tc", 13, "outOfRange")]
    [InlineData("gt3cup", "tc", -1, "outOfRange")]
    [InlineData("gt3cup", "tc", 4.5, "outOfRange")]
    [InlineData("gt3cup", "tc", 6, "atTarget")]
    [InlineData("gt3cup", "brakeBias", 0.7, "outOfRange")]
    [InlineData("gt3cup", "brakeBias", 0.44, "outOfRange")]
    [InlineData("gt3cup", "brakeBias", 0.56004, "atTarget")]
    [InlineData("964", "brakeBias", 0.6, "fixed")]
    [InlineData("sf25", "ersRecharge", 1, "unsupportedAction")]
    [InlineData("gt3cup", "lights", 1, "unsupportedAction")]
    [InlineData("964", "abs", 1, "fixed")]
    [InlineData("964", "tc", 1, "absent")]
    public void Une_cible_impossible_n_envoie_rien(string car, string control, double target, string reason)
    {
        _game.SelectCar(car);
        AssertTargetRejected(reason, control, target);
    }

    [Fact]
    public void Pas_de_cible_en_ligne_ni_si_l_on_ne_sait_pas()
    {
        _game.Online = true;
        AssertTargetRejected("offlineOnly", "tc", 4);

        using var unknown = new CommandProcessor(
            () => _game.Read() with { Online = null }, _controls, (_, _) => Key, () => true, () => 20, _ => { });
        var results = new BlockingCollection<CommandResult>();
        unknown.Submit(new CommandRequest(1, "x", "tc", "set", 4), results.Add);
        Assert.Equal((Outcome.Rejected, "offlineOnly"), Short(Take(results)));
        Assert.Equal(0, _controls.Downs);
    }

    [Fact]
    public void La_cible_respecte_les_refus_habituels()
    {
        _withoutKey.Add("tc-");
        AssertTargetRejected("noKey", "tc", 4);
        _enabled = false;
        AssertTargetRejected("commandsDisabled", "tc", 8);
        _game.IsGameForeground = false;
        AssertTargetRejected("gameNotForeground", "tc", 8);
        _game.Status = GameStatus.Paused;
        AssertTargetRejected("notDriving", "tc", 8);
    }

    /// <summary>Chaque arrêt, provoqué après le deuxième pas : aucun troisième pas ne part.</summary>
    [Theory]
    [InlineData("wheelSame", "externalChange")]
    [InlineData("wheelOpposite", "externalChange")]
    [InlineData("wheelLate", "externalChange")]
    [InlineData("foreground", "gameNotForeground")]
    [InlineData("paused", "notDriving")]
    [InlineData("closed", "gameClosed")]
    [InlineData("disabled", "commandsDisabled")]
    [InlineData("stop", "commandsDisabled")]
    [InlineData("online", "offlineOnly")]
    [InlineData("car", "carChanged")]
    [InlineData("client", "clientGone")]
    [InlineData("key", "noKey")]
    [InlineData("fail", "sendFailed")]
    public void Un_imprevu_arrete_la_cible(string cause, string reason)
    {
        var tc = Catalog.Find("tc")!;
        _controls.After = ups =>
        {
            if (ups != 2)
            {
                return;
            }

            switch (cause)
            {
                case "wheelSame": _game.TurnWheel(tc, "increase"); break;
                case "wheelOpposite": Later(() => _game.TurnWheel(tc, "decrease")); break;
                case "wheelLate": Later(() => _game.TurnWheel(tc, "increase")); break;
                case "foreground": _game.IsGameForeground = false; break;
                case "paused": _game.Status = GameStatus.Paused; break;
                case "closed": _game.Status = GameStatus.Closed; break;
                case "disabled": _enabled = false; break;
                case "stop": Task.Run(_processor.Stop); break;
                case "online": _game.Online = true; break;
                case "car": _game.SelectCar("sf25"); break;
                case "client": _processor.ClientGone(1); break;
                case "key": _withoutKey.Add("tc+"); break;
                case "fail": _controls.Fail = true; break;
            }
        };
        Assert.Equal((Outcome.Stopped, reason), Short(Set("tc", 12)));
        Thread.Sleep(100);
        Assert.Equal(2, _controls.Downs);

        static void Later(Action action) => Task.Run(async () =>
        {
            await Task.Delay(30); // Pendant que le bridge laisse la valeur se poser.
            action();
        });
    }

    [Fact]
    public void Un_pas_sans_effet_ou_inverse_arrete_la_cible()
    {
        _controls.Ignore = true;
        Assert.Equal((Outcome.NoEffect, null), Short(Set("tc", 9)));
        _controls.Ignore = false;
        _controls.Invert = true;
        Assert.Equal((Outcome.NoEffect, "oppositeDirection"), Short(Set("tc", 9)));
        Assert.Equal(2, _controls.Downs);
    }

    [Fact]
    public void Le_meme_appui_des_la_reponse_relance_la_cible()
    {
        var results = new BlockingCollection<CommandResult>();
        var request = new CommandRequest(1, "cible", "tc", "set", 9);
        _controls.Ignore = true;
        _processor.Submit(request, first =>
        {
            _processor.Submit(request, results.Add); // Pendant la réponse, avant que le bridge passe à la suite.
            results.Add(first);
        });
        Assert.Equal((Outcome.NoEffect, null), Short(Take(results)));
        Assert.Equal((Outcome.NoEffect, null), Short(Take(results)));
        Assert.Equal(2, _controls.Downs);
    }

    [Fact]
    public void Un_nouvel_appui_arrete_la_cible_puis_s_execute()
    {
        var results = new BlockingCollection<CommandResult>();
        _controls.After = ups =>
        {
            if (ups == 2)
            {
                _processor.Submit(new CommandRequest(1, "autre", "abs", "increase"), results.Add);
            }
        };
        Assert.Equal((Outcome.Stopped, "superseded"), Short(Set("tc", 12)));
        var other = Take(results);
        Assert.Equal(("autre", Outcome.Confirmed), (other.Id, other.Outcome));
        Assert.Equal(3, _controls.Downs);
    }

    [Fact]
    public void Un_maintien_arrete_aussi_la_cible()
    {
        var results = new BlockingCollection<CommandResult>();
        _controls.After = ups =>
        {
            if (ups == 2)
            {
                Task.Run(() => _processor.Submit(new CommandRequest(1, "regard", "lookLeft", "press"), results.Add));
            }
        };
        Assert.Equal((Outcome.Stopped, "superseded"), Short(Set("tc", 12)));
        Assert.Equal(Outcome.Sent, Take(results).Outcome);
        Assert.Equal(Outcome.Sent, Send("lookLeft", "release").Outcome);
        Assert.Equal(3, _controls.Downs);
    }

    [Fact]
    public void Le_meme_appui_cible_arrete_sans_relancer()
    {
        var results = new BlockingCollection<CommandResult>();
        _controls.After = ups =>
        {
            if (ups == 2)
            {
                _processor.Submit(new CommandRequest(1, "encore", "tc", "set", 12), results.Add);
            }
        };
        Assert.Equal((Outcome.Stopped, "superseded"), Short(Set("tc", 12)));
        Assert.Equal((Outcome.Rejected, "stopRequested"), Short(Take(results)));
        Thread.Sleep(100);
        Assert.Equal(2, _controls.Downs);

        _controls.After = null;
        Assert.Equal(Outcome.Confirmed, Set("tc", 12).Outcome); // L'appui suivant repart normalement.
    }

    [Fact]
    public void Quinze_pas_au_plus()
    {
        _game.SelectCar("sf25");
        var result = Set("diffPower", 50);
        Assert.Equal((Outcome.Stopped, "stepLimit", 35.0), (result.Outcome, result.Reason, result.Value));
        Assert.Equal(15, _controls.Downs);
    }

    [Fact]
    public void Une_cible_depassee_arrete_tout()
    {
        _controls.StepTwice = true;
        Assert.Equal((Outcome.Stopped, "overshoot"), Short(Set("tc", 9)));
        Assert.Equal(2, _controls.Downs); // 6, 8, 10.
    }

    // ------------------------------------------------------------ assistant d'assignation

    [Theory]
    [InlineData("Menu")]
    [InlineData("Paused")]
    [InlineData("Replay")]
    public void Dans_les_menus_rien_ne_part_sans_l_assistant_et_une_frappe_avec(string status)
    {
        _game.Status = Enum.Parse<GameStatus>(status);
        AssertRejected("notDriving", "tc", "increase");
        _assign.Start(1);
        Assert.Equal((Outcome.Sent, null), Short(Send("tc", "increase")));
        Assert.Equal((Outcome.Sent, null), Short(Send("lights", "next")));
        Assert.Equal((Outcome.Sent, null), Short(Send("drs", "toggle"))); // Absent de cette voiture : sans importance ici.
        Assert.Equal((3, 3), (_controls.Downs, _controls.Ups));
        AssertTargetRejected("notDriving", "tc", 4, downs: 3);
    }

    [Fact]
    public void Un_maintien_devient_une_seule_frappe_pendant_l_assistant()
    {
        _game.Status = GameStatus.Menu;
        _assign.Start(1);
        Assert.Equal(Outcome.Sent, Send("starter", "press").Outcome);
        Assert.Equal((1, 1), (_controls.Downs, _controls.Ups));
        AssertRejected("notPressed", "starter", "release", downs: 1);
    }

    [Fact]
    public void L_assistant_garde_les_autres_refus()
    {
        _assign.Start(1);
        _withoutKey.Add("tc+");
        _game.Status = GameStatus.Menu;
        AssertRejected("noKey", "tc", "increase");
        _enabled = false;
        AssertRejected("commandsDisabled", "tc", "decrease");
        _game.IsGameForeground = false;
        AssertRejected("gameNotForeground", "tc", "decrease");
        _game.Status = GameStatus.Spectator;
        AssertRejected("notDriving", "tc", "decrease");
        _game.Status = GameStatus.Unsupported;
        AssertRejected("unsupportedVersion", "tc", "decrease");
        _game.Status = GameStatus.Closed;
        AssertRejected("gameClosed", "tc", "decrease");
    }

    [Fact]
    public void En_conduite_l_assistant_ne_change_rien()
    {
        _assign.Start(1);
        Assert.Equal(Outcome.Confirmed, Send("tc", "increase").Outcome);
        AssertRejected("absent", "drs", "toggle", downs: 1);
    }

    [Theory]
    [InlineData("time")]
    [InlineData("client")]
    [InlineData("request")]
    public void Fins_de_l_assistant(string cause)
    {
        Assert.False(_assign.IsActive); // Jamais actif au démarrage.
        _game.Status = GameStatus.Menu;
        _assign.Start(1);
        _clock = AssignMode.DurationMs - 1;
        _assign.ClientGone(2); // Un autre client : sans effet.
        Assert.Equal(1, _assign.RemainingS);
        Assert.Equal(Outcome.Sent, Send("tc", "increase").Outcome);
        switch (cause)
        {
            case "time": _clock++; break;
            case "client": _assign.ClientGone(1); break;
            case "request": _assign.Stop("test"); break;
        }

        Assert.Null(_assign.RemainingS);
        AssertRejected("notDriving", "tc", "increase", downs: 1);
    }

    // ------------------------------------------------------------ outils

    private CommandResult Set(string control, double target)
    {
        var results = new BlockingCollection<CommandResult>();
        _processor.Submit(new CommandRequest(1, $"s{_nextId++}", control, "set", target), results.Add);
        return Take(results);
    }

    private void AssertTargetRejected(string reason, string control, double target, int downs = 0)
    {
        Assert.Equal((Outcome.Rejected, reason), Short(Set(control, target)));
        Assert.Equal(downs, _controls.Downs);
    }
}
