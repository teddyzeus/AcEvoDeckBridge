using System.Text;
using AcEvoBridge.Controls;
using AcEvoBridge.Protocol;

namespace AcEvoBridge.Tests;

/// <summary>Touches choisies dans le plugin : captation, écriture dans bridge.json, doublons.</summary>
public sealed class KeyChoiceTests : IDisposable
{
    private readonly string _folder = Directory.CreateTempSubdirectory("acevobridge-").FullName;

    public void Dispose() => Directory.Delete(_folder, recursive: true);

    private string FilePath => Path.Combine(_folder, "bridge.json");

    // Code du navigateur : une position, donc le même code de balayage sur tous les claviers.
    [Theory]
    [InlineData("KeyQ", 0x10, false)]
    [InlineData("KeyA", 0x1E, false)]
    [InlineData("Digit3", 0x04, false)]
    [InlineData("Quote", 0x28, false)]
    [InlineData("IntlBackslash", 0x56, false)]
    [InlineData("Home", 0x47, true)]
    [InlineData("End", 0x4F, true)]
    [InlineData("ArrowUp", 0x48, true)]
    [InlineData("Numpad7", 0x47, false)]
    [InlineData("NumpadDivide", 0x35, true)]
    [InlineData("NumpadMultiply", 0x37, false)]
    [InlineData("NumpadEnter", 0x1C, true)]
    [InlineData("Enter", 0x1C, false)]
    [InlineData("F13", 0x64, false)]
    [InlineData("F24", 0x76, false)]
    public void Une_touche_captee_designe_une_position(string code, int scan, bool extended)
    {
        var text = KeyChord.TextFor(code, ctrl: true, shift: true, alt: false, altGr: false)!;
        Assert.True(KeyChord.TryParse(text, out var chord), text);
        Assert.Equal(new KeyCode((ushort)scan, extended), chord.Key);
        Assert.Equal([new KeyCode(0x1D), new KeyCode(0x2A)], chord.Modifiers);
        Assert.StartsWith("Ctrl+Shift+", chord.Label);
        Assert.DoesNotContain("Code:", chord.Label);
    }

    [Theory]
    [InlineData("ShiftLeft")]
    [InlineData("ControlRight")]
    [InlineData("MetaLeft")]
    [InlineData("Escape")]
    [InlineData("F25")]
    [InlineData("Fn")]
    [InlineData("Bidule")]
    [InlineData("")]
    public void Un_code_inconnu_ou_un_modificateur_seul_est_refuse(string code)
    {
        var text = KeyChord.TextFor(code, false, false, false, false);
        Assert.True(text is null || !KeyChord.TryParse(text, out _));
    }

    [Fact]
    public void AltGr_l_emporte_sur_le_ctrl_alt_ajoute_par_Windows() =>
        Assert.Equal("AltGr+Code:Digit3", KeyChord.TextFor("Digit3", ctrl: true, shift: false, alt: true, altGr: true));

    [Theory]
    [InlineData("Alt+Tab", true)]
    [InlineData("Alt+F4", true)]
    [InlineData("Alt+Shift+Tab", true)]
    [InlineData("Ctrl+Alt+Delete", true)]
    [InlineData("Scan:01", true)]
    [InlineData("Scan:E05B", true)]
    [InlineData("Alt+F2", false)]
    [InlineData("Ctrl+Shift+Delete", false)]
    [InlineData("F4", false)]
    public void Touches_reservees(string text, bool reserved)
    {
        Assert.True(KeyChord.TryParse(text, out var chord));
        Assert.Equal(reserved, chord.IsReserved);
    }

    // ------------------------------------------------------------ écriture du fichier

    [Theory]
    [InlineData("{ \"port\": 2000, \"keys\": { \"drs\": \"K\" /* a */, \"tc+\": null, } } // fin", "{ \"port\": 2000, \"keys\": { \"drs\": \"F5\" /* a */, \"tc+\": null, } } // fin")]
    [InlineData("{ \"autre\": { \"drs\": \"K\" }, \"keys\": { \"drs\": null } }", "{ \"autre\": { \"drs\": \"K\" }, \"keys\": { \"drs\": \"F5\" } }")]
    [InlineData("{ \"keys\": { \"drs\": \"A\", \"drs\": \"é\" } }", "{ \"keys\": { \"drs\": \"F5\", \"drs\": \"F5\" } }")]
    [InlineData("{\"keys\":{\"tc+\":\"K\"}}", "{\"keys\":{\n    \"drs\": \"F5\",\"tc+\":\"K\"}}")]
    [InlineData("{\"keys\":{}}", "{\"keys\":{\n    \"drs\": \"F5\"\n  }}")]
    [InlineData("{}", "{\n  \"keys\": {\n    \"drs\": \"F5\"\n  }\n}")]
    [InlineData("{\"port\":2000}", "{\n  \"keys\": {\n    \"drs\": \"F5\"\n  },\"port\":2000}")]
    public void Seule_la_touche_change_dans_le_texte(string before, string after)
    {
        var result = Encoding.UTF8.GetString(ConfigKeyWriter.SetKey(Encoding.UTF8.GetBytes(before), "drs", "F5"));
        Assert.Equal(after, result);
        Assert.Equal("F5", BridgeConfig.Parse(result, _ => { }).Keys["drs"].Label);
    }

    [Fact]
    public void Le_fichier_garde_tout_le_reste()
    {
        var text = "﻿" + BridgeConfig.DefaultJson().Replace("\n", "\r\n").Replace("\"tapMs\": 80", "\"tapMs\": 95 /* à moi */");
        File.WriteAllText(FilePath, text, new UTF8Encoding(false));
        var before = File.ReadAllBytes(FilePath);
        var config = new ConfigFile(FilePath, _ => { });

        Assert.Null(config.SetKey("pitLimiter", "Ctrl+Shift+Code:KeyS"));
        Assert.Equal(95, config.Current.TapMs);
        Assert.Equal(49, config.Current.Keys.Count);
        Assert.Contains("Ctrl+Shift+Code:KeyS", File.ReadAllText(FilePath));

        Assert.Null(config.SetKey("pitLimiter", ""));
        Assert.Equal(48, config.Current.Keys.Count);

        Assert.Null(config.SetKey("pitLimiter", "Ctrl+Shift+S")); // La touche de départ.
        Assert.Equal(before, File.ReadAllBytes(FilePath)); // Octet pour octet.
        Assert.Equal([FilePath], Directory.GetFiles(_folder));
    }

    [Fact]
    public void Un_caractere_special_est_bien_ecrit()
    {
        var config = new ConfigFile(FilePath, _ => { });
        Assert.Null(config.SetKey("drs", "\""));
        Assert.EndsWith("\"", config.Current.Keys["drs"].Label);
    }

    [Theory]
    [InlineData("{ \"keys\": { \"drs\": ")]
    [InlineData("{ \"keys\": [] }")]
    [InlineData("{ \"port\": \"abc\" }")]
    public void Un_fichier_fautif_n_est_pas_touche(string text)
    {
        var config = new ConfigFile(FilePath, _ => { });
        File.WriteAllText(FilePath, text);
        Assert.Equal("configInvalid", config.SetKey("drs", "F5"));
        Assert.Equal(text, File.ReadAllText(FilePath));
        Assert.Equal("Ctrl+Shift+D", config.Current.Keys["drs"].Label); // L'ancienne touche reste.
    }

    [Fact]
    public void Un_fichier_verrouille_est_signale()
    {
        var config = new ConfigFile(FilePath, _ => { });
        using (File.Open(FilePath, FileMode.Open, FileAccess.Read, FileShare.Read))
        {
            Assert.Equal("saveFailed", config.SetKey("drs", "F5"));
        }

        Assert.Equal([FilePath], Directory.GetFiles(_folder));
        Assert.Equal("Ctrl+Shift+D", config.Current.Keys["drs"].Label);
    }

    [Fact]
    public void En_demo_rien_n_est_ecrit()
    {
        var config = new ConfigFile(FilePath, _ => { }, readOnly: true);
        Assert.Null(config.SetKey("drs", "F5"));
        Assert.Equal("F5", config.Current.Keys["drs"].Label);
        Assert.Null(config.SetKey("drs", ""));
        Assert.False(config.Current.Keys.ContainsKey("drs"));
        Assert.False(File.Exists(FilePath));
    }

    // ------------------------------------------------------------ demande du plugin

    [Fact]
    public void Enregistrer_signaler_un_doublon_effacer()
    {
        var config = new ConfigFile(FilePath, _ => { });
        var editor = new KeyEditor(() => config.Current, (c, a) => config.Current.KeyFor(c, a), config.SetKey, _ => { });

        var saved = editor.Apply(Request("drs", "toggle", "Code:Digit7"));
        Assert.Equal((null, 0), (saved.Reason, saved.Conflicts.Count));

        // Même touche par un autre chemin, sur le « + » d'un cycle.
        var twice = editor.Apply(Request("lights", "next", "Scan:08"));
        Assert.Null(twice.Reason);
        Assert.Equal([new KeyConflict("drs", "toggle")], twice.Conflicts);
        Assert.Equal([new KeyConflict("lights", "increase")], editor.Apply(Request("drs", "toggle", "Code:Digit7")).Conflicts);

        var cleared = editor.Apply(new ClientMessage.SetKey("x", "drs", "toggle", Clear: true, null));
        Assert.Equal((null, null), (cleared.Reason, cleared.Key));
        Assert.False(config.Current.Keys.ContainsKey("drs"));
    }

    [Theory]
    [InlineData("klaxon", "pulse", "K", "unknownControl")]
    [InlineData("tc", "toggle", "K", "unsupportedAction")]
    [InlineData("tc", "set", "K", "unsupportedAction")]
    [InlineData("tc", "increase", "Bidule", "invalidKey")]
    [InlineData("tc", "increase", null, "invalidKey")]
    [InlineData("tc", "increase", "", "invalidKey")]
    [InlineData("tc", "increase", "Alt+F4", "reservedKey")]
    public void Refus_sans_rien_ecrire(string control, string action, string? key, string reason)
    {
        var config = BridgeConfig.Parse(BridgeConfig.DefaultJson(), _ => { });
        var editor = new KeyEditor(() => config, config.KeyFor, (_, _) => throw new InvalidOperationException(), _ => { });
        var result = editor.Apply(Request(control, action, key));
        Assert.Equal(reason, result.Reason);
        Assert.Equal(control == "tc" && action == "increase" ? "Ctrl+Shift+2" : null, result.Key); // La touche en place reste.
    }

    private static ClientMessage.SetKey Request(string control, string action, string? key) => new("x", control, action, Clear: false, key);
}
