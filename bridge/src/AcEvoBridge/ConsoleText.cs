using System.Globalization;

namespace AcEvoBridge;

/// <summary>
/// Textes que le joueur voit hors de l'icône : aide (--help), erreurs d'options, fenêtre de la console
/// et journal. Français si Windows est en français, anglais sinon, comme <see cref="TrayText"/>.
/// Les messages du protocole (champ « message ») et les détails techniques des exceptions ne sont pas traduits.
/// </summary>
internal sealed class ConsoleText
{
    public static readonly ConsoleText French = new(true);
    public static readonly ConsoleText English = new(false);

    /// <summary>Langue de l'affichage de Windows ; anglais pour toute langue autre que le français.</summary>
    public static ConsoleText For(CultureInfo culture) => culture.TwoLetterISOLanguageName == "fr" ? French : English;

    public static ConsoleText Current { get; } = For(CultureInfo.CurrentUICulture);

    private readonly bool _french;

    private ConsoleText(bool french) => _french = french;

    public string Code => _french ? "fr" : "en";

    /// <summary>Textes de l'icône dans la même langue (raisons des refus, oui/non).</summary>
    public TrayText Tray => _french ? TrayText.French : TrayText.English;

    private string T(string french, string english) => _french ? french : english;

    // ------------------------------------------------------------ ligne de commande

    public string Usage => T(
        """
        Options :
          (aucune)           lit Assetto Corsa EVO et envoie les touches demandées par le plugin ; icône près de l'horloge
          --demo             jeu factice : aucune touche n'est envoyée, le jeu n'est pas nécessaire
          --car <voiture>    voiture de départ de la démo : gt3cup, 964 ou sf25
          --real-keys        démo : seules les touches de la configuration sont assignées
          --port <numéro>    port, à la place de celui de la configuration
          --console          ouvre une fenêtre qui montre le journal (toujours ouverte en démo)
          --config <fichier> autre fichier de configuration
          --background       n'ouvre pas la fenêtre d'accueil (lancement avec Windows)
          --version          écrit la version et quitte
          --help             cette aide
        """,
        """
        Options:
          (none)            reads Assetto Corsa EVO and sends the keys the plugin asks for; icon near the clock
          --demo            fake game: no key is sent, the game is not needed
          --car <car>       demo starting car: gt3cup, 964 or sf25
          --real-keys       demo: only the keys in the configuration are assigned
          --port <number>   port, instead of the one in the configuration
          --console         opens a window that shows the log (always open in demo)
          --config <file>   another configuration file
          --background      does not open the welcome window (start with Windows)
          --version         prints the version and quits
          --help            this help
        """);

    public string MissingValue(string option) => T($"Il manque une valeur après {option}.", $"Missing value after {option}.");

    public string InvalidPort => T("Port invalide.", "Invalid port.");

    public string UnknownOption(string option) => T($"Option inconnue : {option}", $"Unknown option: {option}");

    public string UnknownDemoCar(string car) =>
        T($"Voiture de démo inconnue : {car} (gt3cup, 964 ou sf25).", $"Unknown demo car: {car} (gt3cup, 964 or sf25).");

    // ------------------------------------------------------------ console

    public string StopHint => T("Ctrl+C pour arrêter.", "Ctrl+C to stop.");

    public string DemoHelp => T(
        "Démo : 1 = 911 GT3 Cup, 2 = 964, 3 = SF25, P = pause, F = premier plan, O = en ligne, J = jeu fermé, V = version inconnue,\n       H = hors piste (menus), T = TC + fait au volant.",
        "Demo: 1 = 911 GT3 Cup, 2 = 964, 3 = SF25, P = pause, F = active window, O = online, J = game closed, V = unknown version,\n      H = off track (menus), T = TC + done on the wheel.");

    public string Started(string version, bool demo) => demo
        ? T($"AcEvoDeck Bridge {version}, mode DÉMO : données factices, aucune touche envoyée.", $"AcEvoDeck Bridge {version}, DEMO mode: fake data, no key sent.")
        : T($"AcEvoDeck Bridge {version}, mode jeu.", $"AcEvoDeck Bridge {version}, game mode.");

    public string DemoForeground(bool foreground) => foreground
        ? T("Démo : ACE au premier plan.", "Demo: ACE is the active window.")
        : T("Démo : ACE en arrière-plan.", "Demo: ACE in the background.");

    public string DemoOnline(bool online) => online ? T("Démo : en ligne.", "Demo: online.") : T("Démo : hors ligne.", "Demo: offline.");

    public string FileMissing(string path) =>
        T($"{path} n'existe pas encore (la démo ne le crée pas)", $"{path} does not exist yet (the demo does not create it)");

    // ------------------------------------------------------------ configuration

    public string ConfigCreated(string path) => T($"Configuration créée : {path}", $"Configuration created: {path}");

    public string ConfigWarning(string warning) => T($"Configuration : {warning}.", $"Configuration: {warning}.");

    public string ConfigRead(string path, int keys) =>
        T($"Configuration lue : {path} ({keys} touches).", $"Configuration read: {path} ({keys} keys).");

    public string ConfigUnreadable(string detail) =>
        T($"Configuration illisible, l'ancienne reste active : {detail}", $"Configuration unreadable, the previous one stays active: {detail}");

    public string KeyNotSaved(string detail) => T($"Touche non enregistrée : {detail}", $"Key not saved: {detail}");

    public string RootNotObject => T("la configuration doit être un objet { … }", "the configuration must be an object { … }");

    public string KeysNotObject => T("« keys » doit être un objet { … }", "\"keys\" must be an object { … }");

    public string KeyNotText(string slot) =>
        T($"la touche de « {slot} » doit être un texte entre guillemets", $"the key of \"{slot}\" must be text in quotes");

    public string NotInteger(string name) => T($"« {name} » doit être un nombre entier", $"\"{name}\" must be a whole number");

    public string NotBoolean(string name) => T($"« {name} » doit être true ou false", $"\"{name}\" must be true or false");

    public string UnknownSlot(string slot) => T($"contrôle inconnu dans « keys » : {slot}", $"unknown control in \"keys\": {slot}");

    public string UnknownKey(string slot, string text) =>
        T($"touche inconnue pour {slot} : « {text} » ; ce contrôle reste sans touche", $"unknown key for {slot}: \"{text}\"; this control stays without a key");

    public string ReservedKey(string slot, string key) =>
        T($"touche réservée pour {slot} : {key} ; ce contrôle reste sans touche", $"reserved key for {slot}: {key}; this control stays without a key");

    public string SameKey(string first, string second, string key) =>
        T($"{first} et {second} utilisent la même touche : {key}", $"{first} and {second} use the same key: {key}");

    public string OutOfBounds(string name, int value, int min, int max, int used) =>
        T($"{name} {value} hors de [{min}, {max}], remplacé par {used}", $"{name} {value} outside [{min}, {max}], replaced by {used}");

    // ------------------------------------------------------------ jeu et plugin

    public string ReadError(string detail) => T($"Erreur de lecture : {detail}", $"Read error: {detail}");

    public string Game(string state) => T($"Jeu : {state}.", $"Game: {state}.");

    public string Closed => T("fermé", "closed");

    public string UnsupportedVersion(string version) =>
        T($"version de la mémoire partagée inconnue ({version}), commandes coupées", $"unknown shared memory version ({version}), commands off");

    public string Menu => T("lancé, hors piste", "running, off track");

    public string Replay => "replay";

    public string Paused => T("pause", "paused");

    public string Spectator => T("voiture d'un autre", "someone else's car");

    public string Driving => T("en conduite", "driving");

    public string CommandsByPlugin(bool enabled) => enabled
        ? T("Commandes permises par le plugin.", "Commands allowed by the plugin.")
        : T("Commandes coupées par le plugin.", "Commands turned off by the plugin.");

    public string CameraOnOtherCar(bool ignored) => ignored
        ? T("La voiture suivie par la caméra n'est pas celle du joueur (detectSpectator est à false : ignoré).",
            "The camera follows a car that is not the player's (detectSpectator is false: ignored).")
        : T("La voiture suivie par la caméra n'est pas celle du joueur.", "The camera follows a car that is not the player's.");

    public string CameraOnPlayer => T("La voiture suivie par la caméra est celle du joueur.", "The camera follows the player's car.");

    // ------------------------------------------------------------ commandes

    public string Command(string control, string action, string? target, string detail) =>
        T($"Commande {control} {action}{(target is null ? "" : $" {target}")} : {detail}.",
          $"Command {control} {action}{(target is null ? "" : $" {target}")}: {detail}.");

    public string GameReacted => T("le jeu a réagi", "the game reacted");

    public string KeySentNoChange => T("touche envoyée, aucun changement", "key sent, no change");

    public string OtherWay(string before, string after) =>
        T($"la valeur a bougé dans l'autre sens ({before} -> {after})", $"the value moved the other way ({before} -> {after})");

    public string KeySent => T("touche envoyée", "key sent");

    public string StoppedAt(string value, string reason) => T($"arrêté à {value}, {reason}", $"stopped at {value}, {reason}");

    public string Refused(string reason) => T($"refusé, {reason}", $"refused, {reason}");

    public string CommandError(string control, string detail) =>
        T($"Erreur pendant la commande {control} : {detail}", $"Error during the {control} command: {detail}");

    public string KeyRefused(string key, string detail) => T($"Touche {key} refusée : {detail}", $"Key {key} refused: {detail}");

    public string KeyReleased(string control, string why) => T($"{control} : touche relâchée ({why}).", $"{control}: key released ({why}).");

    public string KeyNotReleased(string control, string key, string detail) =>
        T($"{control} : la touche {key} n'a pas pu être relâchée : {detail}", $"{control}: key {key} could not be released: {detail}");

    public string ClientGone => T("client déconnecté", "client disconnected");

    public string BridgeStopping => T("arrêt du bridge", "bridge stopping");

    public string OtherCommand => T("autre commande", "another command");

    public string MaxHoldReached => T("durée maximale atteinte", "maximum time reached");

    public string DrivingEnded => T("fin de la conduite", "no longer driving");

    public string NoLongerForeground => T("ACE n'est plus au premier plan", "ACE is no longer the active window");

    // ------------------------------------------------------------ serveur WebSocket

    public string Listening(int port) => T($"Serveur WebSocket à l'écoute sur ws://127.0.0.1:{port}/", $"WebSocket server listening on ws://127.0.0.1:{port}/");

    public string ServerStopped => T("Serveur WebSocket arrêté.", "WebSocket server stopped.");

    public string PortFailed(int port, string detail) => T($"Impossible d'ouvrir le port {port} : {detail}", $"Cannot open port {port}: {detail}");

    public string PortReserved => T(
        " Le port est probablement réservé par Windows (voir « netsh interface ipv4 show excludedportrange protocol=tcp ») : choisissez un autre port dans la configuration du bridge et dans le plugin.",
        " The port is probably reserved by Windows (see \"netsh interface ipv4 show excludedportrange protocol=tcp\"): choose another port in the bridge configuration and in the plugin.");

    public string PortInUse => T(
        " Le port est déjà utilisé (un autre bridge AcEvoDeck ouvert ?) : fermez-le, ou choisissez un autre port dans la configuration.",
        " The port is already in use (another AcEvoDeck bridge open?): close it, or choose another port in the configuration.");

    public string ClientConnected(long id, string endPoint, int count) =>
        T($"Client #{id} connecté ({endPoint}), {count} client(s).", $"Client #{id} connected ({endPoint}), {count} client(s).");

    public string ClientDisconnected(long id, int count) =>
        T($"Client #{id} déconnecté, {count} client(s).", $"Client #{id} disconnected, {count} client(s).");

    public string ClientTooSlow(long id) => T($"Client #{id} trop lent, déconnecté.", $"Client #{id} too slow, disconnected.");

    public string WriteTimeout(long id) =>
        T($"Client #{id} : délai d'écriture dépassé, déconnecté.", $"Client #{id}: write timed out, disconnected.");

    public string HandlerError(string detail) => T($"Erreur dans un gestionnaire d'événement : {detail}", $"Error in an event handler: {detail}");

    public string TooManyClients(int max) =>
        T($"Connexion refusée : {max} clients déjà connectés.", $"Connection refused: {max} clients already connected.");

    // ------------------------------------------------------------ choix des touches (setKey)

    public string KeyChoice(string control, string action, string detail) =>
        T($"Touche de {control} {action} : {detail}.", $"Key for {control} {action}: {detail}.");

    public string KeyCleared => T("touche effacée", "key cleared");

    public string AlsoUsedBy(string controls) => T($", aussi utilisée par {controls}", $", also used by {controls}");

    public string ExplainKey(string reason) => reason switch
    {
        "unknownControl" => T("contrôle inconnu", "unknown control"),
        "unsupportedAction" => T("cette action n'a pas de touche", "this action has no key"),
        "invalidKey" => T("touche inconnue", "unknown key"),
        "reservedKey" => T("touche réservée par Windows ou par les menus", "key reserved by Windows or by the menus"),
        "configInvalid" => T("bridge.json contient une faute", "bridge.json contains an error"),
        _ => T("bridge.json n'a pas pu être écrit", "bridge.json could not be written"),
    };

    // ------------------------------------------------------------ assistant d'assignation

    public string AssignStarted => T(
        "Assistant d'assignation actif pour 5 minutes : les touches partent aussi dans les menus du jeu.",
        "Assignment helper on for 5 minutes: keys are also sent in the game menus.");

    public string AssignStopped(string why) => T($"Assistant d'assignation arrêté ({why}).", $"Assignment helper stopped ({why}).");

    public string AssignTimeUp => T("5 minutes écoulées", "5 minutes elapsed");

    public string FromIcon => T("demandé depuis l'icône", "asked from the icon");

    public string FromPlugin => T("demandé par le plugin", "asked by the plugin");

    // ------------------------------------------------------------ icône

    public string IconUnavailable(string detail) =>
        T($"Icône indisponible, le bridge continue sans elle : {detail}", $"Icon unavailable, the bridge goes on without it: {detail}");

    public string IconError(string detail) => T($"Icône : {detail}", $"Icon: {detail}");

    public string AutoStartUpgraded => T("Lancement avec Windows : inscription mise à jour, sans fenêtre au démarrage.", "Start with Windows: entry updated, no window at startup.");

    public string AutoStartChanged(bool enabled) => enabled
        ? T("Lancement avec Windows : activé par le joueur.", "Start with Windows: turned on by the player.")
        : T("Lancement avec Windows : désactivé par le joueur.", "Start with Windows: turned off by the player.");
}
