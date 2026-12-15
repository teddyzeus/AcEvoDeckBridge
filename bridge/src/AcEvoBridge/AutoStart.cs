using Microsoft.Win32;

namespace AcEvoBridge;

/// <summary>La valeur de registre qui lance le bridge avec Windows ; null si elle n'existe pas.</summary>
internal interface IRunEntry
{
    string? Command { get; set; }
}

/// <summary>Case « Lancer avec Windows ». Décochée tant que le joueur ne la coche pas lui-même.</summary>
internal sealed class AutoStart(IRunEntry entry, string exe)
{
    private string Command => $"\"{exe}\"";

    /// <summary>Faux aussi si l'inscription vise un autre exemplaire du bridge : cocher la case la corrige.</summary>
    public bool Enabled
    {
        get => string.Equals(entry.Command, Command, StringComparison.OrdinalIgnoreCase);
        set => entry.Command = value ? Command : null;
    }
}

/// <summary>Inscription réelle, pour l'utilisateur en cours seulement : aucun droit d'administrateur.</summary>
internal sealed class RegistryRunEntry : IRunEntry
{
    private const string Folder = @"Software\Microsoft\Windows\CurrentVersion\Run";
    private const string Name = "AcEvoDeckBridge";

    public string? Command
    {
        get
        {
            using var key = Registry.CurrentUser.OpenSubKey(Folder);
            return key?.GetValue(Name) as string;
        }
        set
        {
            using var key = Registry.CurrentUser.CreateSubKey(Folder);
            if (value is null)
            {
                key.DeleteValue(Name, throwOnMissingValue: false);
            }
            else
            {
                key.SetValue(Name, value);
            }
        }
    }
}

/// <summary>Inscription factice de la démo : la case se coche, rien n'est écrit.</summary>
internal sealed class MemoryRunEntry : IRunEntry
{
    public string? Command { get; set; }
}
