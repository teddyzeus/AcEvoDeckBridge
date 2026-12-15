using System.Runtime.InteropServices;
using System.Text;

namespace AcEvoBridge;

/// <summary>Le bridge est un programme sans console ; la démo et les essais lui en ouvrent une.</summary>
internal static class ConsoleWindow
{
    /// <summary>Vrai si un autre programme lit notre sortie ou écrit notre entrée (tests, essai du plugin).</summary>
    public static bool IsRedirected => IsRedirectedHandle(-10) || IsRedirectedHandle(-11);

    /// <summary>Ouvre une fenêtre de console à part.</summary>
    public static bool Open()
    {
        var opened = AllocConsole();
        UseUtf8();
        return opened;
    }

    /// <summary>Écrit dans la fenêtre d'où le programme a été lancé, s'il y en a une : aide et erreurs d'options.</summary>
    public static void UseParent()
    {
        if (!IsRedirected)
        {
            AttachConsole(-1);
        }

        UseUtf8();
    }

    public static void UseUtf8()
    {
        try
        {
            Console.OutputEncoding = Encoding.UTF8;
        }
        catch (IOException)
        {
            // Sortie lue par un autre programme, sans console : il faut imposer l'encodage au flux lui-même.
            Console.SetOut(new StreamWriter(Console.OpenStandardOutput(), new UTF8Encoding(false)) { AutoFlush = true });
        }
    }

    private static bool IsRedirectedHandle(int which)
    {
        var handle = GetStdHandle(which);
        return handle != IntPtr.Zero && handle != -1 && GetFileType(handle) != 0 && !GetConsoleMode(handle, out _);
    }

    [DllImport("kernel32.dll")]
    private static extern bool AllocConsole();

    [DllImport("kernel32.dll")]
    private static extern bool AttachConsole(int process);

    [DllImport("kernel32.dll")]
    private static extern IntPtr GetStdHandle(int which);

    [DllImport("kernel32.dll")]
    private static extern uint GetFileType(IntPtr handle);

    [DllImport("kernel32.dll")]
    private static extern bool GetConsoleMode(IntPtr handle, out uint mode);
}
