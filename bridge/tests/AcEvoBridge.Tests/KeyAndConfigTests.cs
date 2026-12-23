using AcEvoBridge.Controls;

namespace AcEvoBridge.Tests;

public sealed class KeyTests
{
    private static readonly ControlDef Any = Catalog.Find("tc")!;

    // Positions physiques identiques sur tous les claviers de PC.
    [Theory]
    [InlineData("F5", "F5", 0x3F, false)]
    [InlineData("f13", "F13", 0x64, false)]
    [InlineData("Num*", "Num*", 0x37, false)]
    [InlineData("Num/", "Num/", 0x35, true)]
    [InlineData("num+", "Num+", 0x4E, false)]
    [InlineData("Home", "Home", 0x47, true)]
    [InlineData("Fin", "End", 0x4F, true)]
    [InlineData("Suppr", "Delete", 0x53, true)]
    [InlineData("1", "1", 0x02, false)]
    [InlineData("Scan:1E", "Scan:1E", 0x1E, false)]
    [InlineData("scan:e047", "Scan:E047", 0x47, true)]
    public void Touche_simple(string text, string label, int scan, bool extended)
    {
        Assert.True(KeyChord.TryParse(text, out var chord));
        Assert.Equal(label, chord.Label);
        Assert.Equal(new KeyCode((ushort)scan, extended), chord.Key);
        Assert.Empty(chord.Modifiers);
    }

    [Theory]
    [InlineData("Ctrl+Maj+F5", "Ctrl+Shift+F5")]
    [InlineData("ctrl + shift + F5", "Ctrl+Shift+F5")]
    [InlineData("Ctrl+Num+", "Ctrl+Num+")]
    [InlineData("Ctrl+Num-", "Ctrl+Num-")]
    [InlineData("AltGr+3", "AltGr+3")]
    [InlineData("Alt+F2", "Alt+F2")]
    [InlineData("Ctrl+Ctrl+K", null)]
    [InlineData("Ctrl+", null)]
    [InlineData("F25", null)]
    [InlineData("Scan:00", null)]
    [InlineData("Bidule", null)]
    [InlineData("", null)]
    public void Combinaisons(string text, string? label)
    {
        Assert.Equal(label is not null, KeyChord.TryParse(text, out var chord));
        Assert.Equal(label, chord?.Label);
    }

    [Fact]
    public void Les_modificateurs_entourent_la_touche()
    {
        Assert.True(KeyChord.TryParse("Ctrl+Shift+F5", out var chord));
        var sent = new List<string>();
        var keyboard = new KeyboardControls((key, down) => sent.Add($"{(down ? "+" : "-")}{key.Scan:X2}"));
        keyboard.Down(Any, "increase", chord);
        Assert.Equal(["+1D", "+2A", "+3F"], sent);
        keyboard.Up(Any, "increase", chord);
        Assert.Equal(["-3F", "-2A", "-1D"], sent.Skip(3));
    }

    [Fact]
    public void Un_echec_relache_tout()
    {
        Assert.True(KeyChord.TryParse("Ctrl+Shift+F5", out var chord));
        var sent = new List<string>();
        var keyboard = new KeyboardControls((key, down) =>
        {
            sent.Add($"{(down ? "+" : "-")}{key.Scan:X2}");
            if (key.Scan == 0x3F)
            {
                throw new InvalidOperationException();
            }
        });
        Assert.Throws<InvalidOperationException>(() => keyboard.Down(Any, "increase", chord));
        Assert.Equal(["+1D", "+2A", "+3F", "-3F", "-2A", "-1D"], sent);
    }

    [Fact]
    public void Le_catalogue_compte_49_controles_et_des_touches_lisibles_sans_doublon()
    {
        var slots = Catalog.All.SelectMany(c => c.Slots).ToList();
        Assert.Equal(49, slots.Count);
        Assert.Equal(49, slots.Distinct().Count());

        var chords = new List<KeyChord>();
        foreach (var control in Catalog.All)
        {
            Assert.Equal(control.Slots.Length, control.DefaultKeys.Length);
            foreach (var text in control.DefaultKeys)
            {
                Assert.True(KeyChord.TryParse(text, out var chord), text);
                Assert.DoesNotContain(chords, c => c.SameKeysAs(chord));
                chords.Add(chord);
            }
        }
    }
}

public sealed class ConfigTests
{
    [Fact]
    public void Le_fichier_cree_se_relit_sans_avertissement_avec_les_touches_conseillees()
    {
        var warnings = new List<string>();
        var config = BridgeConfig.Parse(BridgeConfig.DefaultJson(), warnings.Add);
        Assert.Empty(warnings);
        Assert.Equal((18766, true, 80, false), (config.Port, config.CommandsEnabled, config.TapMs, config.DetectSpectator));
        Assert.Equal(49, config.Keys.Count);
        Assert.Equal("Ctrl+Shift+2", config.KeyFor(Catalog.Find("tc")!, "increase")!.Label);
        Assert.Equal("Ctrl+Shift+1", config.KeyFor(Catalog.Find("tc")!, "decrease")!.Label);
        Assert.Equal("Ctrl+Shift+A", config.KeyFor(Catalog.Find("lights")!, "next")!.Label);
        Assert.Equal("Ctrl+Shift+C", config.KeyFor(Catalog.Find("lights")!, "decrease")!.Label);
    }

    [Fact]
    public void Une_touche_fautive_est_signalee_et_les_autres_restent()
    {
        var warnings = new List<string>();
        var config = BridgeConfig.Parse("""{ "keys": { "tc+": "Bidule", "tc-": "F5", "abs-": "F5", "klaxon": "K", "drs": null } }""", warnings.Add);
        Assert.Equal(["abs-", "tc-"], config.Keys.Keys.Order());
        Assert.Equal(3, warnings.Count); // Inconnue, doublon, contrôle inconnu.
    }

    [Fact]
    public void Le_fichier_est_relu_et_une_erreur_garde_l_ancienne_configuration()
    {
        var folder = Directory.CreateTempSubdirectory("acevobridge-").FullName;
        try
        {
            var path = Path.Combine(folder, "bridge.json");
            var config = new ConfigFile(path, _ => { });
            Assert.True(File.Exists(path));
            Assert.Equal(49, config.Current.Keys.Count);

            Save("""{ "keys": { "pitLimiter": "Ctrl+Maj+S" } }""", 1);
            Assert.Equal("Ctrl+Shift+S", config.Current.Keys.Single().Value.Label);

            Save("""{ "keys": { "pitLimiter": """, 2);
            Assert.Equal("Ctrl+Shift+S", config.Current.Keys.Single().Value.Label);

            Save("""{ "port": "abc" }""", 3);
            Assert.Single(config.Current.Keys);

            void Save(string text, int minute)
            {
                File.WriteAllText(path, text);
                File.SetLastWriteTimeUtc(path, DateTime.UtcNow.AddMinutes(minute));
                config.Reload();
            }
        }
        finally
        {
            Directory.Delete(folder, recursive: true);
        }
    }
}
