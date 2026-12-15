using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using AcEvoBridge.Controls;
using AcEvoBridge.Telemetry;

namespace AcEvoBridge.Protocol;

/// <summary>Messages du bridge, conformes à protocol/PROTOCOLE.md (v1).</summary>
internal static class Messages
{
    public const int Version = 1;

    /// <summary>Ajouts compatibles à la première v1 (§2.1).</summary>
    private static readonly string[] Features = ["keys", "target", "assign"];

    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) },
    };

    public static string Hello(string version, bool demo) =>
        Write(new { Type = "hello", Protocol = Version, Bridge = new { Name = "AcEvoBridge", Version = version, Mode = demo ? "demo" : "game", Features } });

    /// <summary>État sans son numéro, pour comparer deux états ; <see cref="WithSequence"/> l'ajoute à l'envoi.</summary>
    public static string StateBody(GameFrame frame, bool foreground, bool commandsEnabled, int? assignRemainingS = null) => Write(new
    {
        CommandsEnabled = commandsEnabled,
        Game = new { frame.Status, Foreground = foreground, Version = frame.GameVersion, frame.SharedMemoryVersion, frame.Online, frame.Track },
        Assign = assignRemainingS is { } remaining ? new { RemainingS = remaining } : null,
        frame.Car,
        frame.Telemetry,
    });

    public static string WithSequence(string body, long sequence) => $"{{\"type\":\"state\",\"seq\":{sequence},{body[1..]}";

    public static string Controls(GameFrame frame, Func<ControlDef, string, KeyChord?> keyFor) => Write(new
    {
        Type = "controls",
        Car = frame.Car?.Model,
        Items = Catalog.All.Select(control =>
        {
            var state = Capabilities.StateOf(control, frame);
            return new
            {
                control.Id, control.Family, state.Availability, state.Value, state.Min, state.Max, state.Text,
                Keys = Actions.Of(control.Family).ToDictionary(action => action, action => keyFor(control, action)?.Label),
            };
        }),
    });

    public static string Result(CommandResult r) =>
        Write(new { Type = "result", r.Id, r.Control, r.Action, r.Outcome, r.Reason, r.Previous, r.Value, r.Message });

    public static string KeyResult(KeyResult r) => Write(new
    {
        Type = "keyResult", r.Id, r.Control, r.Action, Outcome = r.Reason is null ? "saved" : "rejected", r.Reason, r.Key, r.Conflicts, r.Message,
    });

    public static string Pong() => """{"type":"pong"}""";

    public static string Error(string? id, string code, string message) => Write(new { Type = "error", Id = id, Code = code, Message = message });

    private static string Write<T>(T message) => JsonSerializer.Serialize(message, Options);
}

/// <summary>Un message du plugin.</summary>
internal abstract record ClientMessage
{
    internal sealed record Ping : ClientMessage;

    internal sealed record SetCommandsEnabled(bool Enabled) : ClientMessage;

    internal sealed record Command(string Id, string Control, string Action, double? Target) : ClientMessage;

    /// <summary>Written : écriture de la touche ; null si elle est inconnue. Clear : effacer.</summary>
    internal sealed record SetKey(string Id, string Control, string Action, bool Clear, string? Written) : ClientMessage;

    internal sealed record SetAssignMode(bool Enabled) : ClientMessage;

    internal sealed record Demo(string? Car, GameStatus? Status, bool? Foreground, bool? Online, (string Control, string Action)? Wheel = null) : ClientMessage;

    internal sealed record Invalid(string? Id, string Message) : ClientMessage;

    /// <summary>Lit un message. Ne lève jamais d'exception : un message fautif devient <see cref="Invalid"/>.</summary>
    public static ClientMessage Parse(string text)
    {
        string? id = null;
        try
        {
            using var document = JsonDocument.Parse(text);
            var root = document.RootElement;
            if (root.ValueKind != JsonValueKind.Object)
            {
                return new Invalid(null, "le message doit être un objet JSON");
            }

            id = Optional(root, "id", JsonValueKind.String)?.GetString();
            if (id is { Length: 0 or > 64 })
            {
                return new Invalid(null, "« id » doit avoir de 1 à 64 caractères");
            }

            var type = Text(root, "type");
            switch (type)
            {
                case "ping":
                    return new Ping();
                case "setCommandsEnabled":
                    return new SetCommandsEnabled(Flag(root, "enabled") ?? throw new FormatException("« enabled » manque"));
                case "command":
                    var action = Text(root, "action");
                    var target = Optional(root, "target", JsonValueKind.Number)?.GetDouble();
                    return action == Actions.Set && target is null
                        ? throw new FormatException("« target » manque")
                        : new Command(id ?? throw new FormatException("« id » manque"), Text(root, "control"), action, target);
                case "setKey":
                    var key = KeyOf(root, out var clear);
                    return new SetKey(id ?? throw new FormatException("« id » manque"), Text(root, "control"), Text(root, "action"), clear, key);
                case "setAssignMode":
                    return new SetAssignMode(Flag(root, "enabled") ?? throw new FormatException("« enabled » manque"));
                case "demo":
                    return new Demo(Optional(root, "car", JsonValueKind.String)?.GetString(), StatusOf(root), Flag(root, "foreground"), Flag(root, "online"), WheelOf(root));
                default:
                    return new Invalid(id, $"type inconnu : {type}");
            }
        }
        catch (Exception exception) when (exception is JsonException or FormatException or InvalidOperationException)
        {
            return new Invalid(id, exception is FormatException ? exception.Message : "JSON invalide");
        }
    }

    /// <summary>Touche captée (position et modificateurs), écrite, ou null pour effacer.</summary>
    private static string? KeyOf(JsonElement root, out bool clear)
    {
        if (!root.TryGetProperty("key", out var key))
        {
            throw new FormatException("« key » manque");
        }

        clear = key.ValueKind == JsonValueKind.Null;
        return key.ValueKind switch
        {
            JsonValueKind.Null => null,
            JsonValueKind.String => key.GetString() is { Length: <= 64 } text ? text : null,
            JsonValueKind.Object => KeyChord.TextFor(
                Text(key, "code"), Flag(key, "ctrl") ?? false, Flag(key, "shift") ?? false, Flag(key, "alt") ?? false, Flag(key, "altGr") ?? false),
            _ => throw new FormatException("« key » n'a pas le bon type"),
        };
    }

    private static (string, string)? WheelOf(JsonElement root) =>
        Optional(root, "wheel", JsonValueKind.Object) is { } wheel ? (Text(wheel, "control"), Text(wheel, "action")) : null;

    private static GameStatus? StatusOf(JsonElement root)
    {
        if (Optional(root, "status", JsonValueKind.String)?.GetString() is not { } text)
        {
            return null;
        }

        foreach (var status in Enum.GetValues<GameStatus>())
        {
            if (JsonNamingPolicy.CamelCase.ConvertName(status.ToString()) == text)
            {
                return status;
            }
        }

        throw new FormatException($"« status » inconnu : {text}");
    }

    private static string Text(JsonElement root, string name) =>
        Optional(root, name, JsonValueKind.String)?.GetString() ?? throw new FormatException($"« {name} » manque");

    private static bool? Flag(JsonElement root, string name) => Optional(root, name, JsonValueKind.True, JsonValueKind.False)?.GetBoolean();

    private static JsonElement? Optional(JsonElement root, string name, params JsonValueKind[] kinds)
    {
        if (!root.TryGetProperty(name, out var element) || element.ValueKind == JsonValueKind.Null)
        {
            return null;
        }

        return kinds.Contains(element.ValueKind) ? element : throw new FormatException($"« {name} » n'a pas le bon type");
    }
}
