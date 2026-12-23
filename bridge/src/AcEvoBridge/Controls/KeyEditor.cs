using AcEvoBridge.Protocol;

namespace AcEvoBridge.Controls;

/// <summary>Réponse à « setKey » (protocol/PROTOCOLE.md §3.5). Reason null : enregistré.</summary>
internal sealed record KeyResult(
    string Id, string Control, string Action, string? Reason, string? Key, IReadOnlyList<KeyConflict> Conflicts, string Message);

internal sealed record KeyConflict(string Control, string Action);

/// <summary>Choix d'une touche depuis le plugin : validation, enregistrement, doublons. N'envoie rien au jeu.</summary>
/// <param name="save">Enregistre l'écriture d'une touche (vide pour effacer) ; renvoie la raison de l'échec, ou null.</param>
internal sealed class KeyEditor(Func<BridgeConfig> config, Func<ControlDef, string, KeyChord?> keyFor, Func<string, string, string?> save, Action<string> log)
{
    private readonly object _sync = new();

    public KeyResult Apply(ClientMessage.SetKey request)
    {
        lock (_sync)
        {
            var control = Catalog.Find(request.Control);
            if (control is null || !Actions.Of(control.Family).Contains(request.Action))
            {
                return Answer(control is null ? "unknownControl" : "unsupportedAction", null, []);
            }

            var slot = control.SlotOf(request.Action);
            KeyChord? chord = null;
            if (!request.Clear && (request.Written is null || !KeyChord.TryParse(request.Written, out chord)))
            {
                return Answer("invalidKey", keyFor(control, request.Action)?.Label, []);
            }

            var reason = chord is { IsReserved: true } ? "reservedKey" : save(slot, request.Clear ? "" : request.Written!.Trim());
            if (reason is not null)
            {
                return Answer(reason, keyFor(control, request.Action)?.Label, []);
            }

            var conflicts = chord is null ? [] : config().Keys
                .Where(k => k.Key != slot && k.Value.SameKeysAs(chord))
                .Select(k => Catalog.All.Where(c => c.Slots.Contains(k.Key)).Select(c => new KeyConflict(c.Id, c.ActionOf(k.Key))).Single())
                .ToList();
            return Answer(null, chord?.Label, conflicts);
        }

        KeyResult Answer(string? reason, string? key, IReadOnlyList<KeyConflict> conflicts)
        {
            // Le champ « message » du protocole reste en français ; le journal suit la langue de Windows.
            log(LogLine(request, reason, key, conflicts, ConsoleText.Current));
            return new KeyResult(request.Id, request.Control, request.Action, reason, key, conflicts,
                $"{request.Control} : {Detail(reason, key, conflicts, ConsoleText.French)}");
        }
    }

    /// <summary>Ligne du journal pour une réponse à « setKey », dans la langue de <paramref name="text"/>.</summary>
    internal static string LogLine(ClientMessage.SetKey request, string? reason, string? key, IReadOnlyList<KeyConflict> conflicts, ConsoleText text) =>
        text.KeyChoice(request.Control, request.Action, Detail(reason, key, conflicts, text));

    private static string Detail(string? reason, string? key, IReadOnlyList<KeyConflict> conflicts, ConsoleText text) =>
        reason is not null ? text.Refused(text.ExplainKey(reason))
        : key is null ? text.KeyCleared
        : key + (conflicts.Count == 0 ? "" : text.AlsoUsedBy(string.Join(", ", conflicts.Select(c => c.Control))));
}
