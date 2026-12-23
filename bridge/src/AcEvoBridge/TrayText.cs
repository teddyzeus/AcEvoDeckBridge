using System.Globalization;
using AcEvoBridge.Controls;
using AcEvoBridge.Telemetry;

namespace AcEvoBridge;

/// <summary>Dernier refus, gardé brut : l'icône le rédige dans sa langue.</summary>
internal sealed record ProblemNote(string Control, Outcome Outcome, string? Reason, DateTime At, object? Value = null)
{
    /// <summary>Nom du contrôle dans ACE en français, si le catalogue le connaît.</summary>
    public string FrenchName => Catalog.Find(Control)?.Name ?? Control;
}

/// <summary>
/// Textes de l'icône, de la fenêtre d'accueil et du message de port occupé : français si Windows est en français, anglais sinon.
/// Le journal, la console et l'aide suivent la même règle : voir <see cref="ConsoleText"/>.
/// </summary>
internal sealed record TrayText(
    string Code, string Demo, string DemoPrefix, string Connected, string NotConnected, string NoProblem, string LastProblem,
    string OpenConfig, string OpenLog, string StartWithWindows, string Quit, string Stop, string PortBusy,
    string Closed, string Unsupported, string Menu, string Replay, string Paused, string Spectator, string NotForeground,
    string CommandsOff, string Ready, string AssignLeft, string Yes, string No,
    string Running, string CloseHint, string ShowWindow)
{
    public static readonly TrayText French = new(
        "fr", " DÉMO", "DÉMO · ", "Stream Deck connecté", "Stream Deck non connecté", "Aucun refus", "Dernier refus, {0}",
        "Ouvrir la configuration", "Ouvrir le journal", "Lancer avec Windows", "Quitter", "arrêter",
        "Le bridge ne peut pas ouvrir le port {0}. Un autre bridge est sans doute déjà lancé : regardez les icônes près de l'horloge.\n\nDétails dans le journal :\n{1}",
        "Jeu fermé", "Version du jeu inconnue : commandes coupées", "Hors piste", "Replay", "Pause", "Voiture d'un autre",
        "ACE n'est pas au premier plan", "Commandes coupées", "Prêt : {0}", "ASSIGNATION, encore {0}", "oui", "non",
        "AcEvoDeck Bridge est lancé",
        "Vous pouvez fermer cette fenêtre : le bridge continue de tourner, près de l'horloge (parfois derrière la flèche ^).",
        "Afficher la fenêtre");

    public static readonly TrayText English = new(
        "en", " DEMO", "DEMO · ", "Stream Deck connected", "Stream Deck not connected", "No refusal", "Last refusal, {0}",
        "Open configuration", "Open log", "Start with Windows", "Quit", "stop",
        "The bridge cannot open port {0}. Another bridge is probably running already: look at the icons near the clock.\n\nDetails in the log:\n{1}",
        "Game closed", "Unknown game version: commands off", "Off track", "Replay", "Paused", "Someone else's car",
        "ACE is not the active window", "Commands off", "Ready: {0}", "ASSIGNMENT, {0} left", "yes", "no",
        "AcEvoDeck Bridge is running",
        "You can close this window: the bridge keeps running, near the clock (sometimes behind the ^ arrow).",
        "Show window");

    /// <summary>Langue de l'affichage de Windows ; anglais pour toute langue autre que le français.</summary>
    public static TrayText For(CultureInfo culture) => culture.TwoLetterISOLanguageName == "fr" ? French : English;

    public static TrayText Current { get; } = For(CultureInfo.CurrentUICulture);

    public string State(GameStatus status, string? car, bool foreground, bool commandsEnabled) => status switch
    {
        GameStatus.Closed => Closed,
        GameStatus.Unsupported => Unsupported,
        GameStatus.Menu => Menu,
        GameStatus.Replay => Replay,
        GameStatus.Paused => Paused,
        GameStatus.Spectator => Spectator,
        _ when !foreground => NotForeground,
        _ when !commandsEnabled => CommandsOff,
        _ => string.Format(Ready, car),
    };

    public string Assign(int remainingS) => string.Format(AssignLeft, $"{remainingS / 60}:{remainingS % 60:00}");

    /// <summary>Le dernier refus, dans cette langue : heure, contrôle, ce qui s'est passé.</summary>
    public string Problem(ProblemNote note)
    {
        var control = Code == "fr" ? note.FrenchName : note.Control;
        var reason = note.Reason is { } code ? Explain(code) : "";
        var detail = (Code, note.Outcome) switch
        {
            ("fr", Outcome.NoEffect) => note.Reason is null ? "touche envoyée, aucun changement" : "la valeur a bougé dans l'autre sens",
            (_, Outcome.NoEffect) => note.Reason is null ? "key sent, no change" : "the value moved the other way",
            ("fr", Outcome.Stopped) => $"arrêté à {Show(note.Value)}, {reason}",
            (_, Outcome.Stopped) => $"stopped at {Show(note.Value)}, {reason}",
            ("fr", _) => $"refusé, {reason}",
            _ => $"refused, {reason}",
        };
        return Code == "fr" ? $"{note.At:HH:mm} {control} : {detail}" : $"{note.At:HH:mm} {control}: {detail}";
    }

    public string Show(object? value) => value switch
    {
        null => "?",
        bool b => b ? Yes : No,
        IFormattable f => f.ToString(null, CultureInfo.InvariantCulture),
        _ => value.ToString()!,
    };

    /// <summary>Raison d'un refus ou d'un arrêt, d'après son code du protocole.</summary>
    public string Explain(string reason) => Code == "fr" ? reason switch
    {
        "unknownControl" => "contrôle inconnu",
        "unsupportedAction" => "action non prévue pour ce contrôle",
        "commandsDisabled" => "commandes coupées",
        "gameClosed" => "jeu fermé",
        "unsupportedVersion" => "version de la mémoire partagée inconnue",
        "notDriving" => "hors conduite",
        "absent" => "absent de cette voiture",
        "fixed" => "présent mais fixe sur cette voiture",
        "noKey" => "aucune touche configurée",
        "atLimit" => "borne atteinte",
        "ignitionOff" => "contact coupé",
        "engineRunning" => "moteur déjà en marche",
        "gameNotForeground" => "ACE n'est pas au premier plan",
        "busy" => "trop d'appuis en attente",
        "notPressed" => "aucun appui en cours",
        "sendFailed" => "Windows a refusé la touche",
        "offlineOnly" => "hors ligne seulement",
        "outOfRange" => "cible hors des bornes de la voiture",
        "atTarget" => "déjà à la cible",
        "superseded" => "autre commande reçue",
        "stopRequested" => "second appui : valeur cible arrêtée",
        "externalChange" => "valeur changée au volant",
        "overshoot" => "cible dépassée",
        "stepLimit" => "nombre de pas maximal atteint",
        "carChanged" => "voiture changée",
        "clientGone" => "client déconnecté",
        "oppositeDirection" => "la valeur a bougé dans l'autre sens",
        _ => reason,
    } : reason switch
    {
        "unknownControl" => "unknown control",
        "unsupportedAction" => "action not available for this control",
        "commandsDisabled" => "commands off",
        "gameClosed" => "game closed",
        "unsupportedVersion" => "unknown shared memory version",
        "notDriving" => "not driving",
        "absent" => "this car does not have it",
        "fixed" => "fixed on this car",
        "noKey" => "no key set",
        "atLimit" => "limit reached",
        "ignitionOff" => "ignition off",
        "engineRunning" => "engine already running",
        "gameNotForeground" => "ACE is not the active window",
        "busy" => "too many presses waiting",
        "notPressed" => "nothing held",
        "sendFailed" => "Windows refused the key",
        "offlineOnly" => "offline only",
        "outOfRange" => "target outside the car's limits",
        "atTarget" => "already at target",
        "superseded" => "another command arrived",
        "stopRequested" => "second press: target value stopped",
        "externalChange" => "value changed on the wheel",
        "overshoot" => "target overshot",
        "stepLimit" => "step limit reached",
        "carChanged" => "car changed",
        "clientGone" => "client disconnected",
        "oppositeDirection" => "the value moved the other way",
        _ => reason,
    };
}
