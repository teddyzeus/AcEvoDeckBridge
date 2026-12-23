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
            throw new FormatException(ConsoleText.Current.RootNotObject);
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
            throw new FormatException(ConsoleText.Current.KeysNotObject);
        }

        var slots = Catalog.All.SelectMany(c => c.Slots).ToHashSet();
        foreach (var entry in section.EnumerateObject())
        {
            if (!slots.Contains(entry.Name))
            {
                warn(ConsoleText.Current.UnknownSlot(entry.Name));
                continue;
            }

            keys.Remove(entry.Name); // Emplacement écrit deux fois : le dernier compte.
            if (entry.Value.ValueKind is not (JsonValueKind.String or JsonValueKind.Null))
            {
                throw new FormatException(ConsoleText.Current.KeyNotText(entry.Name));
            }

            var text = entry.Value.GetString() ?? "";
            if (text.Trim().Length == 0)
            {
                continue;
            }

            if (!KeyChord.TryParse(text, out var chord))
            {
                warn(ConsoleText.Current.UnknownKey(entry.Name, text));
                continue;
            }

            if (chord.IsReserved)
            {
                warn(ConsoleText.Current.ReservedKey(entry.Name, chord.Label));
                continue;
            }

            foreach (var (other, _) in keys.Where(k => k.Value.SameKeysAs(chord)))
            {
                warn(ConsoleText.Current.SameKey(other, entry.Name, chord.Label));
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
            throw new FormatException(ConsoleText.Current.NotInteger(name));
        }

        var clamped = Math.Clamp(value, min, max);
        if (clamped != value)
        {
            warn(ConsoleText.Current.OutOfBounds(name, value, min, max, clamped));
        }

        return clamped;
    }

    private static bool ReadBool(JsonElement root, string name, bool fallback) =>
        !root.TryGetProperty(name, out var element) ? fallback : element.ValueKind switch
        {
            JsonValueKind.True => true,
            JsonValueKind.False => false,
            _ => throw new FormatException(ConsoleText.Current.NotBoolean(name)),
        };

    /// <summary>
    /// Fichier créé au premier lancement : chaque contrôle y a sa touche conseillée. En anglais pour tout le monde,
    /// quelle que soit la langue de Windows ; un fichier déjà présent n'est jamais réécrit.
    /// </summary>
    public static string DefaultJson()
    {
        var text = new StringBuilder();
        text.Append("""
            // AcEvoDeck bridge configuration. Save this file: the keys are read again at once, no restart needed.
            // The bridge changes nothing in ACE: the same key must be set here and in the game's Controls menu (keyboard column).
            {
              "port": 18766,               // change it in the plugin too; the bridge must be restarted
              "commandsEnabled": true,     // false: read only, no key is sent
              "tapMs": 80,                 // length of a short press, in milliseconds
              "detectSpectator": false,    // true: refuse commands when the camera follows another car (to check in the game; restart)

              // Recommended keys: assign the same ones in ACE, or put here the ones you already use there.
              // "" = no key: the command is refused.
              // Examples: "K", "F5", "Num+", "Home", "Ctrl+Shift+S" (French key names such as Maj, Origine, Fin, Suppr are accepted too).
              // "Code:KeyQ" or "Scan:10": key given by its position; this is how the plugin writes the letters it captures.
              "keys": {

            """.ReplaceLineEndings("\n"));

        var slots = Catalog.All.SelectMany(c => c.Slots.Select((slot, i) => (Control: c, Slot: slot, Index: i))).ToList();
        for (var n = 0; n < slots.Count; n++)
        {
            var (control, slot, index) = slots[n];
            var entry = $"\"{slot}\": \"{control.DefaultKeys[index]}\"{(n < slots.Count - 1 ? "," : "")}";
            text.Append($"    {entry,-42} // {control.EnglishName}\n");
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
            log(ConsoleText.Current.ConfigCreated(_path));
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
            _current = BridgeConfig.Parse(text, warning => _log(ConsoleText.Current.ConfigWarning(warning)));
            _log(ConsoleText.Current.ConfigRead(_path, _current.Keys.Count));
        }
        catch (IOException)
        {
            // Fichier en cours d'enregistrement : nouvel essai au prochain passage.
        }
        catch (Exception exception) when (exception is JsonException or FormatException or UnauthorizedAccessException)
        {
            _log(ConsoleText.Current.ConfigUnreadable(exception.Message));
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
                _log(ConsoleText.Current.KeyNotSaved(exception.Message));
                return exception is JsonException or FormatException ? "configInvalid" : "saveFailed";
            }
        }
    }
}
