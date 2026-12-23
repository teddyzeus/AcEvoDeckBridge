using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using AcEvoBridge.Controls;

namespace AcEvoBridge.Tests;

/// <summary>bridge.json créé en anglais pour tout le monde ; les anciens fichiers en français restent lus et modifiables.</summary>
public sealed class EnglishConfigTests : IDisposable
{
    private readonly string _folder = Directory.CreateTempSubdirectory("acevobridge-").FullName;

    private string FilePath => Path.Combine(_folder, "bridge.json");

    /// <summary>Le fichier que créait le bridge 0.2.4, commentaires et noms en français.</summary>
    private static byte[] OldFrenchFile => File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory, "fixtures", "bridge-0.2.4-fr.json"));

    public void Dispose() => Directory.Delete(_folder, recursive: true);

    [Fact]
    public void Chaque_controle_a_un_nom_anglais()
    {
        Assert.Equal(Catalog.All.Select(c => c.Id).Order(), Catalog.EnglishNames.Keys.Order());
        Assert.All(Catalog.All, c => Assert.Matches(@"^[A-Za-z0-9 ():,+\-/]+$", c.EnglishName));
        Assert.Equal(Catalog.All.Count, Catalog.All.Select(c => c.EnglishName).Distinct().Count());
        Assert.Equal("Antipatinage (TC)", Catalog.Find("tc")!.Name); // Le nom français reste pour l'icône.
    }

    [Fact]
    public void Le_fichier_cree_est_en_anglais()
    {
        var json = BridgeConfig.DefaultJson();
        Assert.StartsWith("// AcEvoDeck bridge configuration. Save this file", json);
        Assert.DoesNotMatch(@"[àâçéèêëîïôùûœÀÂÇÉÈÊ«»]", json);
        Assert.DoesNotContain(" : ", json);
        Assert.DoesNotMatch(@"\b(touche|touches|conseillée|voiture|redémarrage|aucune)\b", json);
        Assert.All(Catalog.All, c => Assert.Contains($"// {c.EnglishName}\n", json));
        Assert.Contains("    \"tc-\": \"Ctrl+Shift+1\",                     // Traction control (TC)\n", json);
        Assert.Contains("(French key names such as Maj, Origine, Fin, Suppr are accepted too)", json);
    }

    [Theory]
    [InlineData("fr-FR")]
    [InlineData("en-US")]
    [InlineData("de-DE")]
    public void Meme_fichier_quelle_que_soit_la_langue_de_Windows(string culture)
    {
        var before = CultureInfo.CurrentUICulture;
        var english = BridgeConfig.DefaultJson();
        try
        {
            CultureInfo.CurrentUICulture = CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(culture);
            Assert.Equal(english, BridgeConfig.DefaultJson());
            Assert.Equal(english, File.ReadAllText(CreatedFile()));
        }
        finally
        {
            CultureInfo.CurrentUICulture = CultureInfo.CurrentCulture = before;
        }
    }

    [Fact]
    public void Un_ancien_fichier_francais_est_lu_sans_etre_reecrit()
    {
        Assert.Contains("// Configuration du bridge AcEvoDeck.", Encoding.UTF8.GetString(OldFrenchFile));
        File.WriteAllBytes(FilePath, OldFrenchFile);
        var warnings = new List<string>();
        var config = new ConfigFile(FilePath, warnings.Add);

        Assert.Equal(49, config.Current.Keys.Count);
        Assert.Equal("Ctrl+Shift+1", config.Current.Keys["tc-"].Label);
        Assert.DoesNotContain(warnings, w => w.Contains("Configuration :") || w.Contains("Configuration:"));
        Assert.Equal(OldFrenchFile, File.ReadAllBytes(FilePath));
    }

    [Fact]
    public void Une_touche_change_dans_un_ancien_fichier_francais_et_rien_d_autre()
    {
        File.WriteAllBytes(FilePath, OldFrenchFile);
        var config = new ConfigFile(FilePath, _ => { });

        Assert.Null(config.SetKey("brakeBias+", "Ctrl+Shift+F9"));
        var text = File.ReadAllText(FilePath);
        Assert.Equal("Ctrl+Shift+F9", config.Current.Keys["brakeBias+"].Label);
        Assert.Contains("\"brakeBias+\": \"Ctrl+Shift+F9\",", text);
        Assert.Contains("// Répartition du freinage : arrière (-), avant (+)", text);
        Assert.Equal(
            Encoding.UTF8.GetString(OldFrenchFile).Replace("\"brakeBias+\": \"Ctrl+Num+\"", "\"brakeBias+\": \"Ctrl+Shift+F9\""),
            text);
        Assert.DoesNotMatch(new Regex("recommended|conseillée :"), text.Split('\n').Single(l => l.Contains("brakeBias+")));

        Assert.Null(config.SetKey("brakeBias+", "Ctrl+Num+"));
        Assert.Equal(OldFrenchFile, File.ReadAllBytes(FilePath)); // Octet pour octet.
    }

    private string CreatedFile()
    {
        var path = Path.Combine(_folder, $"{Guid.NewGuid():N}.json");
        _ = new ConfigFile(path, _ => { });
        return path;
    }
}
