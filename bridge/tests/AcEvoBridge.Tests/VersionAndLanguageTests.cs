using System.Globalization;
using System.Text.RegularExpressions;
using AcEvoBridge.Controls;
using AcEvoBridge.Telemetry;

namespace AcEvoBridge.Tests;

/// <summary>Langue de l'icône et version visible.</summary>
public sealed class VersionAndLanguageTests
{
    private static readonly BridgeSummary Ready = new(false, GameStatus.Driving, "Ferrari SF25", true, true, null, 1, null);

    [Theory]
    [InlineData("fr-FR", "fr")]
    [InlineData("fr-CA", "fr")]
    [InlineData("fr-BE", "fr")]
    [InlineData("en-US", "en")]
    [InlineData("en-GB", "en")]
    [InlineData("de-DE", "en")]
    [InlineData("it-IT", "en")]
    [InlineData("ja-JP", "en")]
    [InlineData("", "en")]
    public void La_langue_suit_Windows_et_l_anglais_couvre_le_reste(string culture, string expected) =>
        Assert.Equal(expected, TrayText.For(CultureInfo.GetCultureInfo(culture)).Code);

    [Fact]
    public void L_icone_parle_anglais()
    {
        var en = TrayText.English;
        Assert.Equal("Ready: Ferrari SF25", Ready.State(en));
        Assert.Equal("Game closed", (Ready with { Status = GameStatus.Closed }).State(en));
        Assert.Equal("ACE is not the active window", (Ready with { Foreground = false }).State(en));
        Assert.Equal("ASSIGNMENT, 4:05 left", (Ready with { AssignRemainingS = 245 }).Assign(en));
        Assert.Equal("AcEvoDeck DEMO\nReady: Ferrari SF25\nStream Deck connected", (Ready with { Demo = true }).Tooltip(en));
        Assert.Equal("AcEvoDeck\nPrêt : Ferrari SF25\nStream Deck non connecté", (Ready with { Clients = 0 }).Tooltip(TrayText.French));
        Assert.Equal("No refusal", Ready.Problem(en));

        var at = new DateTime(2026, 12, 15, 21, 5, 0);
        Assert.Equal("Last refusal, 21:05 tc: refused, offline only", (Ready with { LastProblem = new("tc", Outcome.Rejected, "offlineOnly", at) }).Problem(en));
        Assert.Equal("Dernier refus, 21:05 Antipatinage (TC) : refusé, hors ligne seulement", (Ready with { LastProblem = new("tc", Outcome.Rejected, "offlineOnly", at) }).Problem(TrayText.French));
        Assert.Equal("21:05 tc: stopped at 4, value changed on the wheel", en.Problem(new("tc", Outcome.Stopped, "externalChange", at, 4)));
        Assert.Equal("21:05 drs: key sent, no change", en.Problem(new("drs", Outcome.NoEffect, null, at)));
        Assert.Equal("21:05 drs: the value moved the other way", en.Problem(new("drs", Outcome.NoEffect, "oppositeDirection", at)));
    }

    /// <summary>Chaque raison que le bridge peut donner a un texte dans les deux langues, et les deux diffèrent.</summary>
    [Fact]
    public void Chaque_raison_a_ses_deux_textes()
    {
        var source = File.ReadAllText(Path.Combine(SourceFolder(), "Controls", "CommandProcessor.cs"));
        var reasons = Regex.Matches(source, "\"([a-z][A-Za-z]+)\"").Select(m => m.Groups[1].Value)
            .Where(code => TrayText.French.Explain(code) != code || TrayText.English.Explain(code) != code).ToHashSet();
        Assert.True(reasons.Count >= 20, string.Join(", ", reasons));
        foreach (var code in reasons)
        {
            Assert.NotEqual(code, TrayText.French.Explain(code));
            Assert.NotEqual(code, TrayText.English.Explain(code));
            Assert.NotEqual(TrayText.French.Explain(code), TrayText.English.Explain(code));
        }
    }

    [Fact]
    public void Les_textes_tiennent_dans_l_infobulle()
    {
        foreach (var text in new[] { TrayText.French, TrayText.English })
        {
            foreach (var status in Enum.GetValues<GameStatus>())
            {
                Assert.True((Ready with { Status = status, Demo = true, Clients = 0 }).Tooltip(text).Length <= 127);
            }
        }
    }

    [Theory]
    [InlineData("--version")]
    [InlineData("-v")]
    public void Version_demandee_en_ligne_de_commande(string option)
    {
        var options = Options.Parse([option]);
        Assert.True(options.Version);
        Assert.False(options.Help);
        Assert.Equal($"AcEvoDeck Bridge {ProjectVersion()}", Options.VersionLine);
        Assert.Contains("--version", ConsoleText.French.Usage);
        Assert.Contains("--version", ConsoleText.English.Usage);
    }

    /// <summary>La version lue par le programme est celle du .csproj, en trois nombres.</summary>
    [Fact]
    public void Une_seule_version_celle_du_projet()
    {
        Assert.Matches(@"^\d+\.\d+\.\d+$", BridgeHost.AppVersion);
        Assert.Equal(ProjectVersion(), BridgeHost.AppVersion);
    }

    private static string ProjectVersion() =>
        Regex.Match(File.ReadAllText(Path.Combine(SourceFolder(), "AcEvoBridge.csproj")), "<Version>([^<]+)</Version>").Groups[1].Value;

    private static string SourceFolder()
    {
        for (var folder = new DirectoryInfo(AppContext.BaseDirectory); folder is not null; folder = folder.Parent)
        {
            var candidate = Path.Combine(folder.FullName, "src", "AcEvoBridge");
            if (File.Exists(Path.Combine(candidate, "AcEvoBridge.csproj")))
            {
                return candidate;
            }
        }

        throw new DirectoryNotFoundException("src/AcEvoBridge introuvable au-dessus des tests");
    }
}
