using System.Text;
using System.Text.Json;
using AcEvoBridge.Controls;

namespace AcEvoBridge;

/// <summary>Configuration du bridge : JSON avec commentaires, relue dès que le fichier est enregistré.</summary>
internal sealed record BridgeConfig
{
    public int Port { get; init; } = 18766;
    public bool CommandsEnabled { get; init; } = true;
    public int TapMs { get; init; } = 80;
    public bool DetectSpectator { get; init; }

    /// <summary>Touches par emplacement (« tc+ », « ignition »…) ; un emplacement sans touche n'y figure pas.</summary>
    public IReadOnlyDictionary<string, KeyChord> Keys { get; init; } = new Dictionary<string, KeyChord>();

    public static string DefaultFolder => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "AcEvoDeck");

    public KeyChord? KeyFor(ControlDef control, string action) => Keys.GetValueOrDefault(control.SlotOf(action));

    /// <summary>Lit une configuration. Une touche incompréhensible est signalée et laissée vide ; un JSON invalide lève une exception.</summary>
    public static BridgeConfig Parse(string json, Action<string> warn)
    {
        using var document = JsonDocument.Parse(json, new JsonDocumentOptions { CommentHandling = JsonCommentHandling.Skip, AllowTrailingCommas = true });
        var root = document.RootElement;
        if (root.ValueKind != JsonValueKind.Object)
        {
            throw new FormatException("la configuration doit être un objet { … }");
        }

        var defaults = new BridgeConfig();
        return new BridgeConfig
        {
            Port = ReadInt(root, "port", defaults.Port, 1024, 65535, warn),
            CommandsEnabled = ReadBool(root, "commandsEnabled", defaults.CommandsEnabled),
            TapMs = ReadInt(root, "tapMs", defaults.TapMs, 20, 1000, warn),
            DetectSpectator = ReadBool(root, "detectSpectator", defaults.DetectSpectator),
            Keys = ReadKeys(root, warn),
        };
    }

    private static Dictionary<string, KeyChord> ReadKeys(JsonElement root, Action<string> warn)
    {
        var keys = new Dictionary<string, KeyChord>();
        if (!root.TryGetProperty("keys", out var section))
        {
            return keys;
        }

        if (section.ValueKind != JsonValueKind.Object)
        {
            throw new FormatException("« keys » doit être un objet { … }");
        }

        var slots = Catalog.All.SelectMany(c => c.Slots).ToHashSet();
        foreach (var entry in section.EnumerateObject())
        {
            if (!slots.Contains(entry.Name))
            {
                warn($"contrôle inconnu dans « keys » : {entry.Name}");
                continue;
            }

            keys.Remove(entry.Name); // Emplacement écrit deux fois : le dernier compte.
            if (entry.Value.ValueKind is not (JsonValueKind.String or JsonValueKind.Null))
            {
                throw new FormatException($"la touche de « {entry.Name} » doit être un texte entre guillemets");
            }

            var text = entry.Value.GetString() ?? "";
            if (text.Trim().Length == 0)
            {
                continue;
            }

            if (!KeyChord.TryParse(text, out var chord))
            {
                warn($"touche inconnue pour {entry.Name} : « {text} » ; ce contrôle reste sans touche");
                continue;
            }

            if (chord.IsReserved)
            {
                warn($"touche réservée pour {entry.Name} : {chord.Label} ; ce contrôle reste sans touche");
                continue;
            }

            foreach (var (other, _) in keys.Where(k => k.Value.SameKeysAs(chord)))
            {
                warn($"{other} et {entry.Name} utilisent la même touche : {chord.Label}");
            }

            keys[entry.Name] = chord;
        }

        return keys;
    }

    private static int ReadInt(JsonElement root, string name, int fallback, int min, int max, Action<string> warn)
    {
        if (!root.TryGetProperty(name, out var element))
        {
            return fallback;
        }

        if (element.ValueKind != JsonValueKind.Number || !element.TryGetInt32(out var value))
        {
            throw new FormatException($"« {name} » doit être un nombre entier");
        }

        var clamped = Math.Clamp(value, min, max);
        if (clamped != value)
        {
            warn($"{name} {value} hors de [{min}, {max}], remplacé par {clamped}");
        }

        return clamped;
    }

    private static bool ReadBool(JsonElement root, string name, bool fallback) =>
        !root.TryGetProperty(name, out var element) ? fallback : element.ValueKind switch
        {
            JsonValueKind.True => true,
            JsonValueKind.False => false,
            _ => throw new FormatException($"« {name} » doit être true ou false"),
        };

    /// <summary>Fichier créé au premier lancement : chaque contrôle y a sa touche conseillée.</summary>
    public static string DefaultJson()
    {
        var text = new StringBuilder();
        text.Append("""
            // Configuration du bridge AcEvoDeck. Enregistrez ce fichier : les touches sont relues aussitôt, sans redémarrer.
            // Le bridge ne change rien dans ACE : il faut la même touche ici et dans le menu Contrôles du jeu (colonne clavier).
            {
              "port": 18766,               // à changer aussi dans le plugin ; demande un redémarrage du bridge
              "commandsEnabled": true,     // false : lecture seule, aucune touche envoyée
              "tapMs": 80,                 // durée d'un appui bref, en millisecondes
              "detectSpectator": false,    // true : refuser les commandes quand la caméra suit une autre voiture (à vérifier en jeu ; redémarrage)

              // Touches conseillées : assignez les mêmes dans ACE, ou mettez ici celles que vous y avez déjà.
              // "" = aucune touche : la commande est refusée.
              // Exemples : "K", "F5", "Num+", "Home", "Ctrl+Shift+S" (Maj, Origine, Fin, Suppr... sont acceptés).
              // "Code:KeyQ" ou "Scan:10" : touche désignée par sa position ; c'est ainsi que le plugin écrit les lettres captées.
              "keys": {

            """.ReplaceLineEndings("\n"));

        var slots = Catalog.All.SelectMany(c => c.Slots.Select((slot, i) => (Control: c, Slot: slot, Index: i))).ToList();
        for (var n = 0; n < slots.Count; n++)
        {
            var (control, slot, index) = slots[n];
            var entry = $"\"{slot}\": \"{control.DefaultKeys[index]}\"{(n < slots.Count - 1 ? "," : "")}";
            text.Append($"    {entry,-42} // {control.Name}\n");
        }

        return text.Append("  }\n}\n").ToString();
    }
}

/// <summary>Le fichier de configuration et sa relecture. Reload s'appelle depuis la boucle principale ; Current se lit de partout.</summary>
internal sealed class ConfigFile
{
    private readonly string _path;
    private readonly Action<string> _log;
    private readonly bool _readOnly;
    private readonly object _sync = new();
    private DateTime _stamp;
    private volatile BridgeConfig _current;

    /// <param name="readOnly">Démo : le fichier n'est ni créé ni modifié, les touches choisies restent en mémoire.</param>
    public ConfigFile(string path, Action<string> log, bool readOnly = false)
    {
        _readOnly = readOnly;
        _path = Path.GetFullPath(path);
        _log = log;
        _current = BridgeConfig.Parse(BridgeConfig.DefaultJson(), _ => { });
        if (!File.Exists(_path) && !readOnly)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_path)!);
            File.WriteAllText(_path, BridgeConfig.DefaultJson());
            log($"Configuration créée : {_path}");
        }

        Reload();
    }

    public BridgeConfig Current => _current;

    public string FilePath => _path;

    /// <summary>Relit le fichier s'il a été enregistré depuis la dernière fois.</summary>
    public void Reload()
    {
        lock (_sync)
        {
            ReloadLocked();
        }
    }

    private void ReloadLocked()
    {
        try
        {
            var stamp = File.GetLastWriteTimeUtc(_path);
            if (stamp == _stamp || !File.Exists(_path))
            {
                return;
            }

            var text = File.ReadAllText(_path);
            _stamp = stamp;
            _current = BridgeConfig.Parse(text, warning => _log($"Configuration : {warning}."));
            _log($"Configuration lue : {_path} ({_current.Keys.Count} touches).");
        }
        catch (IOException)
        {
            // Fichier en cours d'enregistrement : nouvel essai au prochain passage.
        }
        catch (Exception exception) when (exception is JsonException or FormatException or UnauthorizedAccessException)
        {
            _log($"Configuration illisible, l'ancienne reste active : {exception.Message}");
        }
    }

    /// <summary>Enregistre une touche (vide pour l'effacer) sans perdre le reste du fichier. Renvoie la raison de l'échec, ou null.</summary>
    public string? SetKey(string slot, string key)
    {
        lock (_sync)
        {
            if (_readOnly)
            {
                var keys = new Dictionary<string, KeyChord>(_current.Keys);
                keys.Remove(slot);
                if (KeyChord.TryParse(key, out var chord))
                {
                    keys[slot] = chord;
                }

                _current = _current with { Keys = keys };
                return null;
            }

            try
            {
                // Partir du fichier tel qu'il est maintenant : il a pu être modifié à la main depuis la dernière lecture.
                var bytes = ConfigKeyWriter.SetKey(File.ReadAllBytes(_path), slot, key);
                var config = BridgeConfig.Parse(new StreamReader(new MemoryStream(bytes)).ReadToEnd(), _ => { });

                // Écrire à côté puis remplacer : une coupure ne laisse jamais un fichier à moitié écrit.
                var temporary = _path + ".tmp";
                try
                {
                    File.WriteAllBytes(temporary, bytes);
                    File.Move(temporary, _path, overwrite: true);
                }
                finally
                {
                    File.Delete(temporary); // Sans effet si tout s'est bien passé.
                }

                _stamp = File.GetLastWriteTimeUtc(_path);
                _current = config;
                return null;
            }
            catch (Exception exception) when (exception is JsonException or FormatException or IOException or UnauthorizedAccessException)
            {
                _log($"Touche non enregistrée : {exception.Message}");
                return exception is JsonException or FormatException ? "configInvalid" : "saveFailed";
            }
        }
    }
}
