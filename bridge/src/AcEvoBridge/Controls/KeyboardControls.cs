using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.InteropServices;
using AcEvoBridge.Telemetry;

namespace AcEvoBridge.Controls;

/// <summary>Ce qui appuie sur les contrôles du jeu : clavier simulé, ou jeu factice.</summary>
internal interface IGameControls
{
    bool IsGameForeground { get; }

    /// <summary>Enfonce la touche. En cas d'exception, rien ne reste enfoncé.</summary>
    void Down(ControlDef control, string action, KeyChord chord);

    /// <summary>Relâche la touche et ses modificateurs, même si ACE n'est plus au premier plan.</summary>
    void Up(ControlDef control, string action, KeyChord chord);
}

/// <summary>
/// Clavier simulé. L'envoi réel est injecté : les tests passent un enregistreur,
/// seul le mode « jeu » de Program passe <see cref="SendKey"/>.
/// </summary>
internal sealed class KeyboardControls(Action<KeyCode, bool> send) : IGameControls
{
    /// <summary>Écart entre un modificateur et la touche, pour qu'un jeu qui lit le clavier par à-coups voie les deux.</summary>
    private const int ModifierGapMs = 20;

    private volatile Foreground? _lastForeground;

    public bool IsGameForeground
    {
        get
        {
            // Le nom du processus coûte cher à lire : il n'est relu que si la fenêtre active change de processus, ou chaque seconde.
            GetWindowThreadProcessId(GetForegroundWindow(), out var pid);
            var last = _lastForeground;
            if (last is null || last.Pid != pid || Environment.TickCount64 - last.At > 1000)
            {
                last = new Foreground(pid, IsGame(pid), Environment.TickCount64);
                _lastForeground = last;
            }

            return last.IsGame;
        }
    }

    private sealed record Foreground(uint Pid, bool IsGame, long At);

    private static bool IsGame(uint pid)
    {
        try
        {
            using var process = Process.GetProcessById((int)pid);
            return process.ProcessName.Equals(SharedMemorySource.GameProcess, StringComparison.OrdinalIgnoreCase);
        }
        catch (Exception exception) when (exception is ArgumentException or InvalidOperationException or Win32Exception)
        {
            return false;
        }
    }

    public void Down(ControlDef control, string action, KeyChord chord)
    {
        try
        {
            foreach (var modifier in chord.Modifiers)
            {
                send(modifier, true);
            }

            if (chord.Modifiers.Count > 0)
            {
                Thread.Sleep(ModifierGapMs);
            }

            send(chord.Key, true);
        }
        catch
        {
            ReleaseAll(chord);
            throw;
        }
    }

    public void Up(ControlDef control, string action, KeyChord chord)
    {
        if (ReleaseAll(chord) is { } error)
        {
            throw error;
        }
    }

    /// <summary>Relâche tout, sans s'arrêter à la première erreur.</summary>
    private Exception? ReleaseAll(KeyChord chord)
    {
        var error = TryRelease(chord.Key);
        if (chord.Modifiers.Count > 0)
        {
            Thread.Sleep(ModifierGapMs);
        }

        for (var i = chord.Modifiers.Count - 1; i >= 0; i--)
        {
            error = TryRelease(chord.Modifiers[i]) ?? error;
        }

        return error;
    }

    private Exception? TryRelease(KeyCode key)
    {
        try
        {
            send(key, false);
            return null;
        }
        catch (Exception exception)
        {
            return exception;
        }
    }

    /// <summary>Envoie une vraie frappe à Windows.</summary>
    public static void SendKey(KeyCode key, bool down)
    {
        var flags = 0x0008u | (down ? 0u : 0x0002u) | (key.Extended ? 0x0001u : 0u); // SCANCODE | KEYUP | EXTENDEDKEY
        var input = new INPUT { type = 1, U = new InputUnion { ki = new KEYBDINPUT { wScan = key.Scan, dwFlags = flags } } };
        if (SendInput(1, [input], Marshal.SizeOf<INPUT>()) != 1)
        {
            throw new Win32Exception(Marshal.GetLastWin32Error());
        }
    }

    [DllImport("user32.dll", SetLastError = true)]
    private static extern uint SendInput(uint count, INPUT[] inputs, int size);

    [DllImport("user32.dll")]
    private static extern IntPtr GetForegroundWindow();

    [DllImport("user32.dll")]
    private static extern uint GetWindowThreadProcessId(IntPtr window, out uint processId);

    [StructLayout(LayoutKind.Sequential)]
    private struct INPUT
    {
        public uint type;
        public InputUnion U;
    }

    // MOUSEINPUT est le plus grand membre : il donne sa taille à l'union.
    [StructLayout(LayoutKind.Explicit)]
    private struct InputUnion
    {
        [FieldOffset(0)] public MOUSEINPUT mi;
        [FieldOffset(0)] public KEYBDINPUT ki;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct MOUSEINPUT
    {
        public int dx;
        public int dy;
        public uint mouseData;
        public uint dwFlags;
        public uint time;
        public IntPtr dwExtraInfo;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct KEYBDINPUT
    {
        public ushort wVk;
        public ushort wScan;
        public uint dwFlags;
        public uint time;
        public IntPtr dwExtraInfo;
    }
}
