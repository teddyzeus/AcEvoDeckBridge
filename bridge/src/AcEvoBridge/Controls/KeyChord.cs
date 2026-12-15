using System.Globalization;
using System.Runtime.InteropServices;

namespace AcEvoBridge.Controls;

/// <summary>Une touche physique : code de balayage, et drapeau « étendu » (flèches, Origine, Fin, « / » du pavé numérique…).</summary>
internal readonly record struct KeyCode(ushort Scan, bool Extended = false);

/// <summary>Une touche et ses modificateurs. Label : écriture normalisée, montrée au joueur.</summary>
internal sealed record KeyChord(string Label, KeyCode Key, IReadOnlyList<KeyCode> Modifiers)
{
    private const string CodePrefix = "Code:";

    private static readonly KeyCode Ctrl = new(0x1D);
    private static readonly KeyCode Alt = new(0x38);
    private static readonly KeyCode Shift = new(0x2A);
    private static readonly KeyCode AltGr = new(0x38, true);

    private static readonly (string Prefix, string Label, KeyCode Key)[] ModifierNames =
    [
        ("Ctrl+", "Ctrl+", Ctrl),
        ("Shift+", "Shift+", Shift),
        ("Maj+", "Shift+", Shift),
        ("AltGr+", "AltGr+", AltGr),
        ("Alt+", "Alt+", Alt),
    ];

    // Nom normalisé, code Windows, étendu.
    private static readonly (string Name, ushort Vk, bool Extended)[] Named =
    [
        ("Space", 0x20, false), ("Tab", 0x09, false), ("Backspace", 0x08, false), ("Enter", 0x0D, false), ("NumEnter", 0x0D, true),
        ("PageUp", 0x21, true), ("PageDown", 0x22, true), ("End", 0x23, true), ("Home", 0x24, true),
        ("Left", 0x25, true), ("Up", 0x26, true), ("Right", 0x27, true), ("Down", 0x28, true),
        ("Insert", 0x2D, true), ("Delete", 0x2E, true),
        ("Num0", 0x60, false), ("Num1", 0x61, false), ("Num2", 0x62, false), ("Num3", 0x63, false), ("Num4", 0x64, false),
        ("Num5", 0x65, false), ("Num6", 0x66, false), ("Num7", 0x67, false), ("Num8", 0x68, false), ("Num9", 0x69, false),
        ("Num*", 0x6A, false), ("Num+", 0x6B, false), ("Num-", 0x6D, false), ("Num.", 0x6E, false), ("Num/", 0x6F, true),
    ];

    private static readonly Dictionary<string, string> FrenchNames = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Espace"] = "Space", ["Origine"] = "Home", ["Début"] = "Home", ["Fin"] = "End", ["Inser"] = "Insert", ["Suppr"] = "Delete",
        ["PagePréc"] = "PageUp", ["PageSuiv"] = "PageDown", ["Gauche"] = "Left", ["Droite"] = "Right", ["Haut"] = "Up", ["Bas"] = "Down", ["Entrée"] = "Enter",
    };

    /// <summary>KeyboardEvent.code des touches dont le nom ne dépend pas du clavier ; F1 à F24 et Numpad0 à 9 sont traités à part.</summary>
    private static readonly Dictionary<string, string> NamedCodes = new()
    {
        ["Space"] = "Space", ["Tab"] = "Tab", ["Backspace"] = "Backspace", ["Enter"] = "Enter", ["NumpadEnter"] = "NumEnter",
        ["PageUp"] = "PageUp", ["PageDown"] = "PageDown", ["End"] = "End", ["Home"] = "Home", ["Insert"] = "Insert", ["Delete"] = "Delete",
        ["ArrowLeft"] = "Left", ["ArrowUp"] = "Up", ["ArrowRight"] = "Right", ["ArrowDown"] = "Down",
        ["NumpadMultiply"] = "Num*", ["NumpadAdd"] = "Num+", ["NumpadSubtract"] = "Num-", ["NumpadDecimal"] = "Num.", ["NumpadDivide"] = "Num/",
    };

    /// <summary>KeyboardEvent.code des touches désignées par leur position, et leur code de balayage.</summary>
    private static readonly Dictionary<string, ushort> PositionCodes = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Digit1"] = 0x02, ["Digit2"] = 0x03, ["Digit3"] = 0x04, ["Digit4"] = 0x05, ["Digit5"] = 0x06,
        ["Digit6"] = 0x07, ["Digit7"] = 0x08, ["Digit8"] = 0x09, ["Digit9"] = 0x0A, ["Digit0"] = 0x0B, ["Minus"] = 0x0C, ["Equal"] = 0x0D,
        ["KeyQ"] = 0x10, ["KeyW"] = 0x11, ["KeyE"] = 0x12, ["KeyR"] = 0x13, ["KeyT"] = 0x14, ["KeyY"] = 0x15, ["KeyU"] = 0x16,
        ["KeyI"] = 0x17, ["KeyO"] = 0x18, ["KeyP"] = 0x19, ["BracketLeft"] = 0x1A, ["BracketRight"] = 0x1B,
        ["KeyA"] = 0x1E, ["KeyS"] = 0x1F, ["KeyD"] = 0x20, ["KeyF"] = 0x21, ["KeyG"] = 0x22, ["KeyH"] = 0x23, ["KeyJ"] = 0x24,
        ["KeyK"] = 0x25, ["KeyL"] = 0x26, ["Semicolon"] = 0x27, ["Quote"] = 0x28, ["Backquote"] = 0x29, ["Backslash"] = 0x2B,
        ["KeyZ"] = 0x2C, ["KeyX"] = 0x2D, ["KeyC"] = 0x2E, ["KeyV"] = 0x2F, ["KeyB"] = 0x30, ["KeyN"] = 0x31, ["KeyM"] = 0x32,
        ["Comma"] = 0x33, ["Period"] = 0x34, ["Slash"] = 0x35, ["IntlBackslash"] = 0x56,
    };

    /// <summary>
    /// Écriture, pour la configuration, d'une touche captée par une page web (KeyboardEvent.code). Une touche dont le nom change selon
    /// le clavier s'écrit par sa position, « Code:KeyQ ». null si le code est inconnu ou n'est qu'un modificateur.
    /// </summary>
    public static string? TextFor(string code, bool ctrl, bool shift, bool alt, bool altGr)
    {
        string? key = null;
        if (NamedCodes.TryGetValue(code, out var name))
        {
            key = name;
        }
        else if (PositionCodes.ContainsKey(code))
        {
            key = CodePrefix + code;
        }
        else if (code.Length == 7 && code.StartsWith("Numpad", StringComparison.Ordinal) && char.IsAsciiDigit(code[6]))
        {
            key = "Num" + code[6];
        }
        else if (code.Length is 2 or 3 && code[0] == 'F' && char.IsAsciiDigit(code[1]))
        {
            key = code;
        }

        // Windows ajoute Ctrl et Alt de lui-même quand on appuie sur AltGr.
        var modifiers = altGr ? (shift ? "Shift+" : "") + "AltGr+" : (ctrl ? "Ctrl+" : "") + (shift ? "Shift+" : "") + (alt ? "Alt+" : "");
        return key is null ? null : modifiers + key;
    }

    /// <summary>Touches que Windows ou les menus se réservent : Échap, touche Windows, Alt+Tab, Alt+F4, Alt+Espace, Ctrl+Alt+Suppr.</summary>
    public bool IsReserved
    {
        get
        {
            var alt = Modifiers.Contains(Alt);
            return Key.Scan == 0x01 || Key is { Extended: true, Scan: 0x5B or 0x5C }
                || alt && Key is { Extended: false, Scan: 0x0F or 0x3E or 0x39 }
                || alt && Modifiers.Contains(Ctrl) && Key.Scan == 0x53;
        }
    }

    /// <summary>Lit « K », « Num+ », « Ctrl+Maj+S », « Scan:E047 »… Renvoie false si la touche est inconnue.</summary>
    public static bool TryParse(string text, out KeyChord chord)
    {
        chord = null!;
        var rest = text.Replace(" ", "");
        var modifiers = new List<KeyCode>();
        var label = "";
        while (Array.Find(ModifierNames, m => rest.Length > m.Prefix.Length && rest.StartsWith(m.Prefix, StringComparison.OrdinalIgnoreCase)) is { Prefix: not null } modifier)
        {
            if (modifiers.Contains(modifier.Key))
            {
                return false;
            }

            modifiers.Add(modifier.Key);
            label += modifier.Label;
            rest = rest[modifier.Prefix.Length..];
        }

        if (!TryParseKey(rest, modifiers, out var code, out var keyName))
        {
            return false;
        }

        chord = new KeyChord(label + keyName, code, modifiers);
        return true;
    }

    /// <summary>Vrai si les deux écritures actionnent exactement les mêmes touches.</summary>
    public bool SameKeysAs(KeyChord other) =>
        Key == other.Key && Modifiers.Count == other.Modifiers.Count && Modifiers.All(other.Modifiers.Contains);

    private static bool TryParseKey(string name, List<KeyCode> modifiers, out KeyCode code, out string label)
    {
        code = default;
        label = name.ToUpperInvariant();

        if (label.StartsWith("SCAN:", StringComparison.Ordinal))
        {
            var hex = label[5..];
            var extended = hex.Length == 4 && hex.StartsWith("E0", StringComparison.Ordinal);
            if (!ushort.TryParse(extended ? hex[2..] : hex, NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out var scan) || scan is 0 or > 0x7F)
            {
                return false;
            }

            label = "Scan:" + hex;
            code = new KeyCode(scan, extended);
            return true;
        }

        if (name.StartsWith(CodePrefix, StringComparison.OrdinalIgnoreCase))
        {
            var position = name[CodePrefix.Length..];
            if (!PositionCodes.TryGetValue(position, out var scan))
            {
                return false;
            }

            code = new KeyCode(scan);
            label = NameOf(scan) ?? CodePrefix + position;
            return true;
        }

        if (label.Length == 1 && char.IsAsciiLetterOrDigit(label[0]))
        {
            return FromVirtualKey(label[0], false, out code);
        }

        if (label.Length is 2 or 3 && label[0] == 'F' && int.TryParse(label.AsSpan(1), NumberStyles.None, CultureInfo.InvariantCulture, out var f) && f is >= 1 and <= 24)
        {
            return FromVirtualKey((ushort)(0x6F + f), false, out code);
        }

        var english = FrenchNames.GetValueOrDefault(name, name);
        foreach (var key in Named)
        {
            if (key.Name.Equals(english, StringComparison.OrdinalIgnoreCase))
            {
                label = key.Name;
                return FromVirtualKey(key.Vk, key.Extended, out code);
            }
        }

        // Autre caractère ($, ^, ;…) : la touche qui le produit sur le clavier actif, avec Maj ou AltGr s'il le faut.
        if (name.Length != 1 || char.IsControl(name[0]))
        {
            return false;
        }

        var found = VkKeyScan(name[0]);
        if (found == -1)
        {
            return false;
        }

        if ((found & 0x100) != 0 && !modifiers.Contains(Shift))
        {
            modifiers.Add(Shift);
        }

        if ((found & 0x600) == 0x600 && !modifiers.Contains(AltGr))
        {
            modifiers.Add(AltGr);
        }

        label = name;
        return FromVirtualKey((ushort)(found & 0xFF), false, out code);
    }

    private static bool FromVirtualKey(ushort vk, bool extended, out KeyCode code)
    {
        code = new KeyCode((ushort)MapVirtualKey(vk, 0), extended);
        return code.Scan != 0;
    }

    /// <summary>Ce qui est imprimé sur la touche, d'après le clavier actif de Windows ; null si elle ne produit aucun caractère.</summary>
    private static string? NameOf(ushort scan)
    {
        var character = (char)(MapVirtualKey(MapVirtualKey(scan, 1), 2) & 0x7FFF); // Le bit de poids fort signale une touche morte.
        return character > ' ' ? char.ToUpperInvariant(character).ToString() : null;
    }

    [DllImport("user32.dll", EntryPoint = "MapVirtualKeyW")]
    private static extern uint MapVirtualKey(uint code, uint mapType);

    [DllImport("user32.dll", EntryPoint = "VkKeyScanW", CharSet = CharSet.Unicode)]
    private static extern short VkKeyScan(char character);
}
