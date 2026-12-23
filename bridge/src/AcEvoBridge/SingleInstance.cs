using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;

namespace AcEvoBridge;

/// <summary>
/// Un seul bridge par réglage : le second demande au premier de montrer sa fenêtre, puis se ferme.
/// Repose sur un événement nommé, propre à la session Windows ; il disparaît avec le programme qui l'a créé.
/// </summary>
internal sealed class SingleInstance : IDisposable
{
    private readonly EventWaitHandle _show;
    private RegisteredWaitHandle? _wait;

    private SingleInstance(EventWaitHandle show, bool isFirst)
    {
        _show = show;
        IsFirst = isFirst;
    }

    /// <summary>Faux si un bridge lancé avec les mêmes réglages tourne déjà.</summary>
    public bool IsFirst { get; }

    /// <summary>
    /// Nom propre au mode (jeu ou démo), à la configuration et au port demandé : une démo ou un bridge d'essai
    /// ne réveille jamais celui du joueur, ni l'inverse.
    /// </summary>
    public static string NameFor(Options options)
    {
        var key = $"{(options.Demo ? "demo" : "game")}|{options.Port}|{Path.GetFullPath(options.ConfigPath).ToUpperInvariant()}";
        return $@"Local\AcEvoDeckBridge.Show.{Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(key)))[..16]}";
    }

    /// <summary>Null si Windows refuse l'événement (bridge lancé en administrateur, par exemple) : le port occupé tranche alors.</summary>
    public static SingleInstance? Open(string name)
    {
        try
        {
            var show = new EventWaitHandle(false, EventResetMode.AutoReset, name, out var created);
            return new SingleInstance(show, created);
        }
        catch (Exception exception) when (exception is UnauthorizedAccessException or IOException or WaitHandleCannotBeOpenedException)
        {
            return null;
        }
    }

    /// <summary>Côté second exemplaire : le premier montre sa fenêtre, avec le droit de passer au premier plan.</summary>
    public void AskToShow()
    {
        AllowSetForegroundWindow(-1);
        _show.Set();
    }

    /// <summary>Côté premier exemplaire. Une demande arrivée avant cet appel n'est pas perdue.</summary>
    public void Listen(Action show) =>
        _wait = ThreadPool.RegisterWaitForSingleObject(_show, (_, _) => show(), null, Timeout.Infinite, executeOnlyOnce: false);

    public void Dispose()
    {
        _wait?.Unregister(null);
        _show.Dispose();
    }

    [DllImport("user32.dll")]
    private static extern bool AllowSetForegroundWindow(int process);
}
