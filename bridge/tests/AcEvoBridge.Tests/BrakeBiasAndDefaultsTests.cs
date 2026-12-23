using AcEvoBridge.Controls;
using AcEvoBridge.Telemetry;

namespace AcEvoBridge.Tests;

/// <summary>Touches de départ sans lettre seule, depuis 0.2.3 : une configuration existante garde les siennes.</summary>
public sealed class DefaultKeyTests
{
    [Theory]
    [InlineData("lights", "next", "Ctrl+Shift+A")]
    [InlineData("ignition", "toggle", "Ctrl+Shift+I")]
    [InlineData("starter", "press", "Ctrl+Shift+J")]
    [InlineData("hazards", "toggle", "Ctrl+Shift+E")]
    [InlineData("rainLights", "toggle", "Ctrl+Shift+Z")]
    public void Les_lettres_seules_deviennent_des_combinaisons(string control, string action, string expected)
    {
        var config = BridgeConfig.Parse(BridgeConfig.DefaultJson(), _ => { });
        Assert.Equal(expected, config.KeyFor(Catalog.Find(control)!, action)!.Label);
    }

    /// <summary>Seules les caméras gardent une touche sans modificateur : F1 à F6.</summary>
    [Fact]
    public void Aucune_touche_de_depart_n_est_une_lettre_seule()
    {
        var single = Catalog.All.SelectMany(control => control.DefaultKeys.Select(key => (control.Id, key)))
            .Where(entry => !new[] { "Ctrl+", "Shift+", "Alt+" }.Any(entry.key.Contains))
            .ToList();
        Assert.All(single, entry => Assert.Matches("^F[1-6]$", entry.key));
    }

    /// <summary>Une configuration déjà écrite (avec I, J, E, R, A en clair) n'est ni réécrite ni complétée de force.</summary>
    [Fact]
    public void Une_configuration_existante_garde_ses_touches()
    {
        var folder = Directory.CreateTempSubdirectory("acevobridge-").FullName;
        try
        {
            var path = Path.Combine(folder, "bridge.json");
            const string text = """
                // Configuration d'un joueur, écrite avant 0.2.3.
                { "keys": { "ignition": "I", "starter": "J", "hazards": "E", "rainLights": "R", "lights+": "A" } }
                """;
            File.WriteAllText(path, text);
            var before = File.ReadAllBytes(path);

            var config = new ConfigFile(path, _ => { });
            var current = config.Current;
            Assert.Equal("I", current.KeyFor(Catalog.Find("ignition")!, "toggle")!.Label);
            Assert.Equal("J", current.KeyFor(Catalog.Find("starter")!, "press")!.Label);
            Assert.Equal("E", current.KeyFor(Catalog.Find("hazards")!, "toggle")!.Label);
            Assert.Equal("R", current.KeyFor(Catalog.Find("rainLights")!, "toggle")!.Label);
            Assert.Equal("A", current.KeyFor(Catalog.Find("lights")!, "next")!.Label);
            Assert.Equal(before, File.ReadAllBytes(path));
        }
        finally
        {
            Directory.Delete(folder, recursive: true);
        }
    }
}

/// <summary>Valeur cible de la répartition (depuis 0.2.3) : fraction du champ du jeu, tolérance, 50 pas au plus.</summary>
public sealed partial class CommandTests
{
    [Fact]
    public void La_repartition_va_a_une_cible_non_entiere()
    {
        // 911 GT3 Cup de la démo : 0,56, bornes 0,45 à 0,6, pas de 0,002.
        var result = Set("brakeBias", 0.552);
        Assert.Equal((Outcome.Confirmed, null), Short(result));
        Assert.Equal(0.552, (double)result.Value!, 6);
        Assert.Equal(Enumerable.Repeat("decrease", 4), _controls.Actions);
    }

    [Fact]
    public void La_repartition_monte_aussi()
    {
        _game.SelectCar("sf25"); // 0,55.
        var result = Set("brakeBias", 0.552);
        Assert.Equal((Outcome.Confirmed, null), Short(result));
        Assert.Equal(["increase"], _controls.Actions);
    }

    /// <summary>Une cible à moins de 1e-4 d'un cran compte comme ce cran ; entre deux crans, le bridge s'arrête au dépassement.</summary>
    [Fact]
    public void La_repartition_se_compare_avec_tolerance()
    {
        Assert.Equal(Outcome.Confirmed, Set("brakeBias", 0.55205).Outcome);
        Assert.Equal(4, _controls.Downs);

        var result = Set("brakeBias", 0.549); // 0,552 → 0,550 → 0,548 : dépassé.
        Assert.Equal((Outcome.Stopped, "overshoot"), Short(result));
        Assert.Equal(0.548, (double)result.Value!, 6);
        Assert.Equal(6, _controls.Downs);
    }

    [Fact]
    public void Cinquante_pas_au_plus_pour_la_repartition()
    {
        var result = Set("brakeBias", 0.45); // 55 pas depuis 0,56.
        Assert.Equal((Outcome.Stopped, "stepLimit"), Short(result));
        Assert.Equal(0.46, (double)result.Value!, 6);
        Assert.Equal(50, _controls.Downs);
        Assert.Equal(50, Catalog.Find("brakeBias")!.MaxTargetSteps);
        Assert.Equal(15, Catalog.Find("tc")!.MaxTargetSteps);
    }

    [Fact]
    public void La_recuperation_d_ers_reste_sans_cible()
    {
        AssertTargetRejected("outOfRange", "tc", 4.5);
        _game.SelectCar("sf25");
        AssertTargetRejected("unsupportedAction", "ersRecharge", 0.5);
    }
}
