namespace AcEvoBridge.Controls;

internal enum Family
{
    Setting,
    Toggle,
    Cycle,
    Pulse,
    Hold,
}

/// <summary>Comment savoir si la voiture a ce contrôle.</summary>
internal enum Rule
{
    /// <summary>Bloc electronics : modifiable, sinon fixe si une valeur ou un maximum existe, sinon absent.</summary>
    Setting,

    /// <summary>Bloc instrumentation : absent si le maximum vaut 0 ou -1.</summary>
    Instrument,

    /// <summary>Toujours actionnable : le drapeau du jeu est trompeur (contact, limiteur, démarreur).</summary>
    Always,

    /// <summary>Actionnable sur une voiture à ERS, malgré le drapeau douteux.</summary>
    Ers,

    /// <summary>Le jeu ne dit rien.</summary>
    Unknown,
}

/// <summary>Noms des actions du protocole.</summary>
internal static class Actions
{
    public const string Increase = "increase";
    public const string Decrease = "decrease";
    public const string Toggle = "toggle";
    public const string Next = "next";
    public const string Pulse = "pulse";
    public const string Press = "press";
    public const string Release = "release";

    /// <summary>Valeur cible : se sert des touches de increase et decrease, donc absente de <see cref="Of"/>.</summary>
    public const string Set = "set";

    /// <summary>Actions permises par famille, dans l'ordre du protocole.</summary>
    public static string[] Of(Family family) => family switch
    {
        Family.Setting => [Increase, Decrease],
        Family.Toggle => [Toggle],
        Family.Cycle => [Next, Increase, Decrease],
        Family.Pulse => [Pulse],
        _ => [Press, Release],
    };
}

/// <summary>
/// Un contrôle d'ACE. Field : champ lu pour son état (null = aucun). DefaultKeys : la touche conseillée,
/// ou les deux (« - » puis « + ») pour un réglage ou un cycle.
/// </summary>
internal sealed record ControlDef(string Id, Family Family, Rule Rule, string? Field, string Name)
{
    public string[] DefaultKeys { get; init; } = [];

    /// <summary>Nom anglais, écrit dans le bridge.json créé au premier lancement. Name reste le nom du menu Contrôles d'ACE en français.</summary>
    public string EnglishName => Catalog.EnglishNames[Id];

    /// <summary>Durée d'un appui bref, si ce contrôle demande autre chose que la valeur générale.</summary>
    public int? TapMs { get; init; }
    public int MaxHoldMs { get; init; } = 10_000;

    /// <summary>Valeur cible permise : pas pour la récupération d'ERS, dont le pas réel n'est pas connu.</summary>
    public bool AllowsTarget => Family == Family.Setting && Id != "ersRecharge";

    /// <summary>Répartition : cible en fraction du champ du jeu (0,552), au pas de 0,002. Les autres réglages vont par entiers.</summary>
    public bool FractionalTarget => Id == "brakeBias";

    /// <summary>Pas au plus pour une valeur cible : 50 pour la répartition (10 %), 15 sinon.</summary>
    public int MaxTargetSteps => FractionalTarget ? 50 : 15;

    public bool HasTwoKeys => Family is Family.Setting or Family.Cycle;

    /// <summary>Noms des touches de ce contrôle dans la configuration : « tc- » et « tc+ », ou « ignition ».</summary>
    public string[] Slots => HasTwoKeys ? [Id + "-", Id + "+"] : [Id];

    public string SlotOf(string action) => action switch
    {
        Actions.Decrease => Id + "-",
        Actions.Increase or Actions.Next => Id + "+",
        _ => Id,
    };

    /// <summary>Action du protocole qui désigne un emplacement, pour nommer un contrôle qui partage une touche.</summary>
    public string ActionOf(string slot) => !HasTwoKeys ? Actions.Of(Family)[0] : slot == Slots[0] ? Actions.Decrease : Actions.Increase;
}

/// <summary>
/// Les 49 contrôles de la première version. En ajouter un = ajouter une ligne, et son champ dans FrameMapper s'il a un état.
/// Touches par défaut : surtout Ctrl+Maj, pour ne pas gêner celles du jeu. Le joueur met les mêmes dans ACE.
/// </summary>
internal static class Catalog
{
    public static readonly IReadOnlyList<ControlDef> All =
    [
        Setting("tc", Rule.Setting, "tc_level", "Antipatinage (TC)", ["Ctrl+Shift+1", "Ctrl+Shift+2"]),
        Setting("tcCut", Rule.Setting, "tc_cut_level", "Antipatinage TC Cut", ["Ctrl+Shift+3", "Ctrl+Shift+4"]),
        Setting("abs", Rule.Setting, "abs_level", "ABS", ["Ctrl+Shift+5", "Ctrl+Shift+6"]),
        Setting("esc", Rule.Setting, "esc_level", "ESC", ["Ctrl+Shift+7", "Ctrl+Shift+8"]),
        Setting("brakeBias", Rule.Setting, "brake_bias", "Répartition du freinage : arrière (-), avant (+)", ["Ctrl+Num-", "Ctrl+Num+"]),
        Setting("ebb", Rule.Setting, "ebb_level", "EBB", ["Ctrl+Shift+9", "Ctrl+Shift+0"]),
        Setting("engineMap", Rule.Setting, "engine_map_level", "Cartographie moteur", ["Ctrl+Shift+K", "Ctrl+Shift+L"]),
        Setting("performanceMode", Rule.Setting, "active_performance_mode", "Mode performance", ["Ctrl+Shift+O", "Ctrl+Shift+P"]),
        Setting("ersRecharge", Rule.Setting, "ers_recharge_map", "ERS Recharging Map", ["Ctrl+Shift+F", "Ctrl+Shift+G"]),
        Setting("ersDeployment", Rule.Setting, "ers_deployment_map", "ERS Deployment Map", ["Ctrl+Shift+T", "Ctrl+Shift+Y"]),
        Setting("diffPower", Rule.Setting, "diff_power_level", "Différentiel, puissance", ["Ctrl+Shift+Delete", "Ctrl+Shift+Insert"]),
        Setting("diffCoast", Rule.Setting, "diff_coast_level", "Différentiel, glisse", ["Ctrl+Shift+End", "Ctrl+Shift+Home"]),
        Setting("wipers", Rule.Instrument, "wiper_level", "Essuie-glaces", ["Ctrl+Shift+W", "Ctrl+Shift+X"]),
        new("lights", Family.Cycle, Rule.Instrument, "main_light_stage", "Feux") { DefaultKeys = ["Ctrl+Shift+C", "Ctrl+Shift+A"] },
        One("ignition", Family.Toggle, Rule.Always, "is_ignition_on", "Activer/désactiver allumage", "Ctrl+Shift+I"),
        One("pitLimiter", Family.Toggle, Rule.Always, "is_pitlimiter_on", "Limiteur de stand", "Ctrl+Shift+S"),
        One("ersHeat", Family.Toggle, Rule.Setting, "is_ers_heat_charging_on", "Charge thermique ERS", "Ctrl+Shift+H"),
        // Actif seulement tant que la touche est tenue (relevé du 2026-12-20) ; 30 s : plus qu'aucune ligne droite.
        One("ersOvertake", Family.Hold, Rule.Ers, "is_ers_overtake_mode_on", "Dépassement ERS", "Ctrl+Shift+B") with { MaxHoldMs = 30_000 },
        One("drs", Family.Toggle, Rule.Setting, "is_drs_open", "DRS", "Ctrl+Shift+D"),
        One("rainLights", Family.Toggle, Rule.Instrument, "rain_lights", "Lumières de pluie", "Ctrl+Shift+Z"),
        One("indicatorLeft", Family.Toggle, Rule.Instrument, "direction_light_left", "Indicateur de direction gauche", "Ctrl+Shift+F10"),
        One("indicatorRight", Family.Toggle, Rule.Instrument, "direction_light_right", "Indicateur de direction droit", "Ctrl+Shift+F11"),
        One("hazards", Family.Toggle, Rule.Instrument, "warning_lights", "Feux de détresse", "Ctrl+Shift+E"),
        One("starter", Family.Hold, Rule.Always, "is_engine_running", "Démarreur", "Ctrl+Shift+J") with { MaxHoldMs = 5_000 },
        One("flash", Family.Hold, Rule.Instrument, "flashing_lights", "Appels de phares", "Ctrl+Shift+U"),
        One("horn", Family.Hold, Rule.Unknown, null, "Klaxon", "Ctrl+Shift+F12"),
        One("lookLeft", Family.Hold, Rule.Unknown, null, "Regarder à gauche", "Ctrl+Num4"),
        One("lookRight", Family.Hold, Rule.Unknown, null, "Regarder à droite", "Ctrl+Num6"),
        One("lookBack", Family.Hold, Rule.Unknown, null, "Regarder derrière", "Ctrl+Num5"),
        One("retractableLights", Family.Toggle, Rule.Instrument, "are_headlights_visible", "Phares rétractables", "Ctrl+Shift+N"),
        One("cameraDriving", Family.Pulse, Rule.Unknown, null, "Caméra pilotable", "F1"),
        One("cameraOnboard", Family.Pulse, Rule.Unknown, null, "Caméra à bord", "F6"),
        One("cameraOnboardFree", Family.Pulse, Rule.Unknown, null, "Vue libre à bord", "F2"),
        One("cameraTrack", Family.Pulse, Rule.Unknown, null, "Caméra circuit", "F3"),
        One("cameraHelicopter", Family.Pulse, Rule.Unknown, null, "Caméra hélicoptère", "F5"),
    ];

    private static readonly Dictionary<string, ControlDef> ById = All.ToDictionary(c => c.Id);

    /// <summary>
    /// Noms anglais. Ceux du menu Contrôles d'ACE en anglais ne sont pas relevés : noms clairs, ceux du guide public ;
    /// les deux noms déjà en anglais dans l'interface française du jeu (cartes ERS) sont repris tels quels.
    /// </summary>
    internal static readonly IReadOnlyDictionary<string, string> EnglishNames = new Dictionary<string, string>
    {
        ["tc"] = "Traction control (TC)",
        ["tcCut"] = "Traction control TC Cut",
        ["abs"] = "ABS",
        ["esc"] = "ESC",
        ["brakeBias"] = "Brake bias: rear (-), front (+)",
        ["ebb"] = "EBB",
        ["engineMap"] = "Engine map",
        ["performanceMode"] = "Performance mode",
        ["ersRecharge"] = "ERS Recharging Map",
        ["ersDeployment"] = "ERS Deployment Map",
        ["diffPower"] = "Differential, power",
        ["diffCoast"] = "Differential, coast",
        ["wipers"] = "Wipers",
        ["lights"] = "Lights",
        ["ignition"] = "Ignition on/off",
        ["pitLimiter"] = "Pit limiter",
        ["ersHeat"] = "ERS heat charging",
        ["ersOvertake"] = "ERS overtake",
        ["drs"] = "DRS",
        ["rainLights"] = "Rain light",
        ["indicatorLeft"] = "Left indicator",
        ["indicatorRight"] = "Right indicator",
        ["hazards"] = "Hazard lights",
        ["starter"] = "Starter",
        ["flash"] = "Headlight flash",
        ["horn"] = "Horn",
        ["lookLeft"] = "Look left",
        ["lookRight"] = "Look right",
        ["lookBack"] = "Look back",
        ["retractableLights"] = "Retractable headlights",
        ["cameraDriving"] = "Driving camera",
        ["cameraOnboard"] = "Onboard camera",
        ["cameraOnboardFree"] = "Free onboard view",
        ["cameraTrack"] = "Track camera",
        ["cameraHelicopter"] = "Helicopter camera",
    };

    public static ControlDef? Find(string id) => ById.GetValueOrDefault(id);

    private static ControlDef Setting(string id, Rule rule, string field, string name, string[] keys) =>
        new(id, Family.Setting, rule, field, name) { DefaultKeys = keys };

    private static ControlDef One(string id, Family family, Rule rule, string? field, string name, string key) =>
        new(id, family, rule, field, name) { DefaultKeys = [key] };
}
