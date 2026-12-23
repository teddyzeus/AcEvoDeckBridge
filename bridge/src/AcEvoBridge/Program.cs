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
    Console.Error.WriteLine(ConsoleText.Current.Usage);
    return 2;
}

if (options.Help || options.Version)
{
    ConsoleWindow.UseParent();
    Console.WriteLine(options.Help ? ConsoleText.Current.Usage : Options.VersionLine);
    return 0;
}

// Lancé par un autre programme (tests, essai du plugin) : ni fenêtre, ni icône en démo, ni message à fermer.
var automated = ConsoleWindow.IsRedirected;

// Déjà lancé avec les mêmes réglages : l'autre montre sa fenêtre, celui-ci se ferme sans rien dire.
using var instance = automated && options.Demo ? null : SingleInstance.Open(SingleInstance.NameFor(options));
if (instance is { IsFirst: false })
{
    if (!automated)
    {
        if (!options.Background)
        {
            instance.AskToShow();
        }

        return 0;
    }

    instance.Dispose(); // Lancé par un autre programme : c'est le port qui tranche, comme avant.
}

// Avant toute fenêtre : textes et logo nets à tous les agrandissements de Windows.
Application.SetHighDpiMode(HighDpiMode.PerMonitorV2);
Application.SetCompatibleTextRenderingDefault(false);

var hasConsole = !automated && (options.Demo || options.ShowConsole) && ConsoleWindow.Open();
if (automated)
{
    ConsoleWindow.UseUtf8();
}

using var log = new Log(Path.Combine(Path.GetDirectoryName(Path.GetFullPath(options.ConfigPath))!, "logs"));
log.Write(ConsoleText.Current.Started(BridgeHost.AppVersion, options.Demo));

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
    instance?.Dispose(); // Celui-ci ne tournera pas : il ne doit répondre à aucun autre.
    if (!automated)
    {
        MessageBox.Show(string.Format(TrayText.Current.PortBusy, port, log.FilePath), "AcEvoDeck Bridge", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    return 1;
}

// En démo, la case « Lancer avec Windows » est factice : rien n'est écrit dans le registre.
var autoStart = new AutoStart(demo is null ? new RegistryRunEntry() : new MemoryRunEntry(), Environment.ProcessPath!);
if (!automated && demo is null)
{
    try
    {
        if (autoStart.Upgrade())
        {
            log.Write(ConsoleText.Current.AutoStartUpgraded);
        }
    }
    catch (Exception exception) when (exception is UnauthorizedAccessException or IOException or System.Security.SecurityException)
    {
        log.Write(ConsoleText.Current.IconError(exception.Message)); // Registre protégé : le bridge continue, la fenêtre s'ouvrira avec Windows.
    }
}

using var tray = automated && demo is not null ? null : new Tray(new Tray.Commands(
    () => host.Summary, host.StopAssign, () => OpenInNotepad(config.FilePath), () => OpenInNotepad(log.FilePath),
    autoStart,
    quit.Set, () => { host.StopCommands(); quit.Set(); }, log.Write));

if (tray is not null)
{
    if (instance is { IsFirst: true })
    {
        instance.Listen(tray.ShowWindow);
    }

    // Double-clic du joueur : lui dire que le bridge tourne. Ni avec Windows, ni lancé par un autre programme.
    if (!automated && !options.Background)
    {
        tray.ShowWindow();
    }
}

static void OpenInNotepad(string path)
{
    if (!File.Exists(path))
    {
        throw new FileNotFoundException(ConsoleText.Current.FileMissing(path));
    }

    using var notepad = Process.Start(new ProcessStartInfo("notepad.exe") { ArgumentList = { path } });
}

Console.WriteLine(ConsoleText.Current.StopHint);
if (demo is null || !hasConsole)
{
    quit.Wait();
}
else
{
    Console.WriteLine(ConsoleText.Current.DemoHelp);
    while (!quit.Wait(100))
    {
        while (Console.KeyAvailable)
        {
            DemoKeys.Handle(Console.ReadKey(intercept: true).KeyChar, demo, log.Write);
        }
    }
}

instance?.Dispose(); // Un bridge en train de se fermer ne répond plus aux autres.
return 0;

/// <summary>Options de la ligne de commande.</summary>
internal sealed record Options(bool Demo, bool RealKeys, string Car, int? Port, string ConfigPath, bool ShowConsole, bool Help, bool Version = false, bool Background = false)
{
    /// <summary>Réponse à --version.</summary>
    public static string VersionLine => $"AcEvoDeck Bridge {BridgeHost.AppVersion}";

    /// <summary>Lit la ligne de commande ; erreurs rédigées dans la langue de <paramref name="text"/> (celle de Windows par défaut).</summary>
    public static Options Parse(string[] args, ConsoleText? text = null)
    {
        text ??= ConsoleText.Current;
        var options = new Options(false, false, "gt3cup", null, Path.Combine(BridgeConfig.DefaultFolder, "bridge.json"), false, false);
        for (var i = 0; i < args.Length; i++)
        {
            string Next() => ++i < args.Length ? args[i] : throw new ArgumentException(text.MissingValue(args[i - 1]));
            options = args[i] switch
            {
                "--demo" => options with { Demo = true },
                "--real-keys" => options with { RealKeys = true },
                "--console" => options with { ShowConsole = true },
                "--car" => options with { Car = Next() },
                "--port" => options with { Port = int.TryParse(Next(), out var port) && port is >= 0 and <= 65535 ? port : throw new ArgumentException(text.InvalidPort) },
                "--config" => options with { ConfigPath = Next() },
                AutoStart.BackgroundOption => options with { Background = true },
                "--help" or "-h" => options with { Help = true },
                "--version" or "-v" => options with { Version = true },
                var other => throw new ArgumentException(text.UnknownOption(other)),
            };
        }

        return options.Car is "gt3cup" or "964" or "sf25" ? options : throw new ArgumentException(text.UnknownDemoCar(options.Car));
    }
}

/// <summary>Touches de la fenêtre du bridge, en démo (aide : <see cref="ConsoleText.DemoHelp"/>).</summary>
internal static class DemoKeys
{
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
                log(ConsoleText.Current.DemoForeground(demo.IsGameForeground));
                break;
            case 'o':
                demo.Online = !demo.Online;
                log(ConsoleText.Current.DemoOnline(demo.Online));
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
