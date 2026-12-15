using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Windows.Forms;
using AcEvoBridge;
using AcEvoBridge.Controls;
using AcEvoBridge.Telemetry;

[assembly: SupportedOSPlatform("windows")]

Options options;
try
{
    options = Options.Parse(args);
}
catch (ArgumentException exception)
{
    ConsoleWindow.UseParent();
    Console.Error.WriteLine(exception.Message);
    Console.Error.WriteLine(Options.Usage);
    return 2;
}

if (options.Help || options.Version)
{
    ConsoleWindow.UseParent();
    Console.WriteLine(options.Help ? Options.Usage : Options.VersionLine);
    return 0;
}

// Lancé par un autre programme (tests, essai du plugin) : ni fenêtre, ni icône en démo, ni message à fermer.
var automated = ConsoleWindow.IsRedirected;
var hasConsole = !automated && (options.Demo || options.ShowConsole) && ConsoleWindow.Open();
if (automated)
{
    ConsoleWindow.UseUtf8();
}

using var log = new Log(Path.Combine(Path.GetDirectoryName(Path.GetFullPath(options.ConfigPath))!, "logs"));
log.Write($"AcEvoDeck Bridge {BridgeHost.AppVersion}, mode {(options.Demo ? "DÉMO : données factices, aucune touche envoyée" : "jeu")}.");

var config = new ConfigFile(options.ConfigPath, log.Write, readOnly: options.Demo);
var port = options.Port ?? config.Current.Port;
var demo = options.Demo ? new DemoSource(options.Car) : null;

// Seul endroit où l'envoi réel de touches est branché, et jamais en démo.
using var host = demo is not null
    ? new BridgeHost(demo, demo, () => config.Current, log.Write, port, config.Reload, demo, options.RealKeys, saveKey: config.SetKey)
    : new BridgeHost(
        new SharedMemorySource(config.Current.DetectSpectator, log.Write), new KeyboardControls(KeyboardControls.SendKey),
        () => config.Current, log.Write, port, config.Reload, saveKey: config.SetKey);

using var quit = new ManualResetEventSlim();
void Quit(PosixSignalContext context)
{
    host.StopCommands(); // D'abord relâcher les touches : Windows ne laisse que quelques secondes.
    context.Cancel = true;
    quit.Set();
}

using var interrupt = PosixSignalRegistration.Create(PosixSignal.SIGINT, Quit);
using var terminate = PosixSignalRegistration.Create(PosixSignal.SIGTERM, Quit);
using var close = PosixSignalRegistration.Create(PosixSignal.SIGHUP, Quit);

if (!host.Start())
{
    if (!automated)
    {
        MessageBox.Show(string.Format(TrayText.Current.PortBusy, port, log.FilePath), "AcEvoDeck Bridge", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    return 1;
}

// En démo, la case « Lancer avec Windows » est factice : rien n'est écrit dans le registre.
using var tray = automated && demo is not null ? null : new Tray(new Tray.Commands(
    () => host.Summary, host.StopAssign, () => OpenInNotepad(config.FilePath), () => OpenInNotepad(log.FilePath),
    new AutoStart(demo is null ? new RegistryRunEntry() : new MemoryRunEntry(), Environment.ProcessPath!),
    quit.Set, () => { host.StopCommands(); quit.Set(); }, log.Write));

static void OpenInNotepad(string path)
{
    if (!File.Exists(path))
    {
        throw new FileNotFoundException($"{path} n'existe pas encore (la démo ne le crée pas)");
    }

    using var notepad = Process.Start(new ProcessStartInfo("notepad.exe") { ArgumentList = { path } });
}

Console.WriteLine("Ctrl+C pour arrêter.");
if (demo is null || !hasConsole)
{
    quit.Wait();
}
else
{
    Console.WriteLine(DemoKeys.Help);
    while (!quit.Wait(100))
    {
        while (Console.KeyAvailable)
        {
            DemoKeys.Handle(Console.ReadKey(intercept: true).KeyChar, demo, log.Write);
        }
    }
}

return 0;

/// <summary>Options de la ligne de commande.</summary>
internal sealed record Options(bool Demo, bool RealKeys, string Car, int? Port, string ConfigPath, bool ShowConsole, bool Help, bool Version = false)
{
    /// <summary>Réponse à --version.</summary>
    public static string VersionLine => $"AcEvoDeck Bridge {BridgeHost.AppVersion}";

    public const string Usage = """
        Options :
          (aucune)          lit Assetto Corsa EVO et envoie les touches demandées par le plugin ; icône près de l'horloge
          --demo            jeu factice : aucune touche n'est envoyée, le jeu n'est pas nécessaire
          --car <voiture>   voiture de départ de la démo : gt3cup, 964 ou sf25
          --real-keys       démo : seules les touches de la configuration sont assignées
          --port <numéro>   port, à la place de celui de la configuration
          --console         ouvre une fenêtre qui montre le journal (toujours ouverte en démo)
          --config <fichier> autre fichier de configuration
          --version         écrit la version et quitte
          --help            cette aide
        """;

    public static Options Parse(string[] args)
    {
        var options = new Options(false, false, "gt3cup", null, Path.Combine(BridgeConfig.DefaultFolder, "bridge.json"), false, false);
        for (var i = 0; i < args.Length; i++)
        {
            string Next() => ++i < args.Length ? args[i] : throw new ArgumentException($"Il manque une valeur après {args[i - 1]}.");
            options = args[i] switch
            {
                "--demo" => options with { Demo = true },
                "--real-keys" => options with { RealKeys = true },
                "--console" => options with { ShowConsole = true },
                "--car" => options with { Car = Next() },
                "--port" => options with { Port = int.TryParse(Next(), out var port) && port is >= 0 and <= 65535 ? port : throw new ArgumentException("Port invalide.") },
                "--config" => options with { ConfigPath = Next() },
                "--help" or "-h" => options with { Help = true },
                "--version" or "-v" => options with { Version = true },
                var other => throw new ArgumentException($"Option inconnue : {other}"),
            };
        }

        return options.Car is "gt3cup" or "964" or "sf25" ? options : throw new ArgumentException($"Voiture de démo inconnue : {options.Car}");
    }
}

/// <summary>Touches de la fenêtre du bridge, en démo.</summary>
internal static class DemoKeys
{
    public const string Help = "Démo : 1 = 911 GT3 Cup, 2 = 964, 3 = SF25, P = pause, F = premier plan, O = en ligne, J = jeu fermé, V = version inconnue,\n       H = hors piste (menus), T = TC + fait au volant.";

    public static void Handle(char key, DemoSource demo, Action<string> log)
    {
        switch (char.ToLowerInvariant(key))
        {
            case '1': demo.SelectCar("gt3cup"); break;
            case '2': demo.SelectCar("964"); break;
            case '3': demo.SelectCar("sf25"); break;
            case 'p': Switch(demo, GameStatus.Paused); break;
            case 'j': Switch(demo, GameStatus.Closed); break;
            case 'v': Switch(demo, GameStatus.Unsupported); break;
            case 'h': Switch(demo, GameStatus.Menu); break;
            case 't': demo.TurnWheel(Catalog.Find("tc")!, Actions.Increase); break;
            case 'f':
                demo.IsGameForeground = !demo.IsGameForeground;
                log($"Démo : ACE {(demo.IsGameForeground ? "au premier plan" : "en arrière-plan")}.");
                break;
            case 'o':
                demo.Online = !demo.Online;
                log($"Démo : {(demo.Online ? "en ligne" : "hors ligne")}.");
                break;
        }
    }

    private static void Switch(DemoSource demo, GameStatus status) =>
        demo.Status = demo.Status == status ? GameStatus.Driving : status;
}

/// <summary>Journal dans la console et dans un fichier par jour.</summary>
internal sealed class Log : IDisposable
{
    private const int KeptDays = 7;

    private readonly object _sync = new();
    private readonly string _folder;
    private DateTime _day;
    private StreamWriter? _file;

    /// <summary>Le fichier du jour.</summary>
    public string FilePath => PathOf(DateTime.Now);

    private string PathOf(DateTime day) => Path.Combine(_folder, $"bridge-{day:yyyy-MM-dd}.log");

    public Log(string folder)
    {
        _folder = folder;
        Directory.CreateDirectory(folder);
    }

    public void Write(string message)
    {
        var now = DateTime.Now;
        lock (_sync)
        {
            Console.WriteLine($"{now:HH:mm:ss.fff}  {message}");
            try
            {
                if (_file is null || _day != now.Date)
                {
                    Open(now.Date);
                }

                _file!.WriteLine($"{now:HH:mm:ss.fff}  {message}");
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                // Journal indisponible (disque plein, dossier protégé) : la console suffit, le bridge continue.
            }
        }
    }

    private void Open(DateTime day)
    {
        _file?.Dispose();
        _file = null;
        _file = new StreamWriter(new FileStream(PathOf(day), FileMode.Append, FileAccess.Write, FileShare.ReadWrite)) { AutoFlush = true };
        _day = day;

        // Seulement les journaux écrits par le bridge lui-même.
        foreach (var old in Directory.GetFiles(_folder, "bridge-????-??-??.log").Where(f => File.GetLastWriteTime(f) < day.AddDays(-KeptDays)))
        {
            File.Delete(old);
        }
    }

    public void Dispose() => _file?.Dispose();
}
