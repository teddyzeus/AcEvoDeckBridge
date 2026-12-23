using System.Globalization;
using System.Reflection;
using System.Text.RegularExpressions;
using AcEvoBridge.Controls;
using AcEvoBridge.Protocol;
using AcEvoBridge.Telemetry;

namespace AcEvoBridge.Tests;

/// <summary>Aide, erreurs d'options, console et journal dans la langue de Windows.</summary>
public sealed class ConsoleTextTests
{
    private static readonly ConsoleText Fr = ConsoleText.French;
    private static readonly ConsoleText En = ConsoleText.English;

    [Theory]
    [InlineData("fr-FR")]
    [InlineData("fr-CA")]
    [InlineData("en-US")]
    [InlineData("de-DE")]
    [InlineData("ja-JP")]
    [InlineData("")]
    public void Meme_regle_de_langue_que_l_icone(string culture)
    {
        var info = CultureInfo.GetCultureInfo(culture);
        Assert.Equal(TrayText.For(info).Code, ConsoleText.For(info).Code);
        Assert.Same(TrayText.For(info), ConsoleText.For(info).Tray);
    }

    [Fact]
    public void L_aide_existe_dans_les_deux_langues_avec_les_memes_options()
    {
        static string[] OptionsOf(string usage) => Regex.Matches(usage, @"--[a-z-]+").Select(m => m.Value).ToArray();

        Assert.StartsWith("Options :", Fr.Usage);
        Assert.StartsWith("Options:", En.Usage);
        Assert.Equal(["--demo", "--car", "--real-keys", "--port", "--console", "--config", "--background", "--version", "--help"], OptionsOf(Fr.Usage));
        Assert.Equal(OptionsOf(Fr.Usage), OptionsOf(En.Usage));
        Assert.Equal(Fr.Usage.Split('\n').Length, En.Usage.Split('\n').Length);
        Assert.Contains("fake game: no key is sent", En.Usage);
        Assert.Contains("jeu factice : aucune touche n'est envoyée", Fr.Usage);
    }

    [Fact]
    public void Les_colonnes_de_l_aide_sont_alignees()
    {
        // Descriptions alignées sur une même colonne dans chaque langue.
        foreach (var (usage, column) in new[] { (En.Usage, 20), (Fr.Usage, 21) })
        {
            var lines = usage.Split('\n').Skip(1).ToArray();
            Assert.Equal(10, lines.Length);
            Assert.All(lines, line =>
            {
                Assert.StartsWith("  ", line);
                Assert.Equal(' ', line[column - 1]);
                Assert.NotEqual(' ', line[column]);
            });
        }
    }

    [Theory]
    [InlineData(new[] { "--bogus" }, "Option inconnue : --bogus", "Unknown option: --bogus")]
    [InlineData(new[] { "--port" }, "Il manque une valeur après --port.", "Missing value after --port.")]
    [InlineData(new[] { "--port", "abc" }, "Port invalide.", "Invalid port.")]
    [InlineData(new[] { "--port", "70000" }, "Port invalide.", "Invalid port.")]
    [InlineData(new[] { "--demo", "--car", "f40" }, "Voiture de démo inconnue : f40 (gt3cup, 964 ou sf25).", "Unknown demo car: f40 (gt3cup, 964 or sf25).")]
    public void Les_erreurs_d_options_suivent_la_langue(string[] args, string french, string english)
    {
        Assert.Equal(french, Assert.Throws<ArgumentException>(() => Options.Parse(args, Fr)).Message);
        Assert.Equal(english, Assert.Throws<ArgumentException>(() => Options.Parse(args, En)).Message);
    }

    [Fact]
    public void La_console_de_demo_dans_les_deux_langues()
    {
        Assert.Equal("Ctrl+C pour arrêter.", Fr.StopHint);
        Assert.Equal("Ctrl+C to stop.", En.StopHint);

        // Mêmes touches, dans le même ordre.
        static string Keys(string help) => string.Concat(Regex.Matches(help, @"\b([0-9A-Z]) =").Select(m => m.Groups[1].Value));
        Assert.Equal("123PFOJVHT", Keys(Fr.DemoHelp));
        Assert.Equal(Keys(Fr.DemoHelp), Keys(En.DemoHelp));

        // La deuxième ligne commence sous la première touche.
        foreach (var help in new[] { Fr.DemoHelp, En.DemoHelp })
        {
            var lines = help.Split('\n');
            Assert.Equal(lines[0].IndexOf('1'), lines[1].IndexOf('H'));
        }

        Assert.Equal("AcEvoDeck Bridge 9.9.9, DEMO mode: fake data, no key sent.", En.Started("9.9.9", demo: true));
        Assert.Equal("AcEvoDeck Bridge 9.9.9, mode jeu.", Fr.Started("9.9.9", demo: false));
        Assert.Equal("Demo: offline.", En.DemoOnline(false));
    }

    [Fact]
    public void Le_journal_des_commandes_suit_la_langue()
    {
        var request = new CommandRequest(1, "a", "tc", "increase");
        Assert.Equal("Commande tc increase : 3 -> 4.", CommandProcessor.LogLine(request, Outcome.Confirmed, null, 3, 4, Fr));
        Assert.Equal("Command tc increase: 3 -> 4.", CommandProcessor.LogLine(request, Outcome.Confirmed, null, 3, 4, En));
        Assert.Equal("Command tc increase: refused, offline only.", CommandProcessor.LogLine(request, Outcome.Rejected, "offlineOnly", 3, 3, En));
        Assert.Equal("Command lights toggle: no -> yes.", CommandProcessor.LogLine(request with { Control = "lights", Action = "toggle" }, Outcome.Confirmed, null, false, true, En));

        var target = new CommandRequest(1, "b", "brakeBias", "target", 0.552);
        Assert.Equal("Commande brakeBias target 0.552 : arrêté à 0.548, cible dépassée.", CommandProcessor.LogLine(target, Outcome.Stopped, "overshoot", 0.56, 0.548, Fr));
        Assert.Equal("Command brakeBias target 0.552: stopped at 0.548, target overshot.", CommandProcessor.LogLine(target, Outcome.Stopped, "overshoot", 0.56, 0.548, En));
    }

    [Fact]
    public void Le_journal_des_touches_suit_la_langue()
    {
        var request = new ClientMessage.SetKey("k", "tc", "increase", false, "Ctrl+Shift+T");
        KeyConflict[] conflicts = [new("abs", "increase")];
        Assert.Equal("Touche de tc increase : Ctrl+Shift+T, aussi utilisée par abs.", KeyEditor.LogLine(request, null, "Ctrl+Shift+T", conflicts, Fr));
        Assert.Equal("Key for tc increase: Ctrl+Shift+T, also used by abs.", KeyEditor.LogLine(request, null, "Ctrl+Shift+T", conflicts, En));
        Assert.Equal("Key for tc increase: refused, key reserved by Windows or by the menus.", KeyEditor.LogLine(request, "reservedKey", null, [], En));
        Assert.Equal("Key for tc increase: key cleared.", KeyEditor.LogLine(request, null, null, [], En));
    }

    /// <summary>Le champ « message » du protocole ne change pas avec la langue de Windows (protocole v1 inchangé).</summary>
    [Fact]
    public void Le_message_du_protocole_reste_en_francais()
    {
        var demo = new DemoSource("gt3cup");
        using var processor = new CommandProcessor(() => demo.Read(), demo, (_, _) => null, () => true, () => 20, _ => { });
        var results = new System.Collections.Concurrent.BlockingCollection<CommandResult>();
        processor.Submit(new CommandRequest(1, "x", "tc", "increase"), results.Add);

        Assert.True(results.TryTake(out var result, 5000));
        Assert.Equal(Outcome.Rejected, result.Outcome);
        Assert.Equal($"tc : refusé, {TrayText.French.Explain(result.Reason!)}", result.Message);
    }

    /// <summary>Chaque texte a sa version anglaise, sans accent ni mot français oublié.</summary>
    [Fact]
    public void Tous_les_textes_anglais_sont_traduits()
    {
        var same = new HashSet<string> { nameof(ConsoleText.Replay), nameof(ConsoleText.Code), nameof(ConsoleText.Tray) };
        var checkedCount = 0;
        foreach (var member in typeof(ConsoleText).GetMembers(BindingFlags.Public | BindingFlags.Instance))
        {
            string? Text(ConsoleText text) => member switch
            {
                PropertyInfo { PropertyType: var t } p when t == typeof(string) => (string?)p.GetValue(text),
                MethodInfo { ReturnType: var t, IsSpecialName: false } m when t == typeof(string) && m.DeclaringType == typeof(ConsoleText) =>
                    (string?)m.Invoke(text, m.GetParameters().Select(Sample).ToArray()),
                _ => null,
            };

            if (same.Contains(member.Name) || Text(En) is not { } english)
            {
                continue;
            }

            checkedCount++;
            Assert.NotEqual(Text(Fr), english);
            Assert.DoesNotMatch(@"[àâçéèêëîïôùûœÀÂÇÉÈÊ«»]", english);
            Assert.DoesNotMatch(@"\b(le|la|les|des|du|est|pour|touche|commande|arrêt)\b", english);
            Assert.DoesNotContain(" :", english);
        }

        Assert.True(checkedCount > 60, $"{checkedCount} textes vérifiés");
    }

    private static object Sample(ParameterInfo parameter) => parameter.ParameterType switch
    {
        var t when t == typeof(string) => parameter.Name == "reason" ? "invalidKey" : "x",
        var t when t == typeof(int) => 1,
        var t when t == typeof(long) => 1L,
        var t when t == typeof(bool) => true,
        var t => throw new InvalidOperationException($"type de paramètre non prévu : {t}"),
    };
}
