using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using AcEvoBridge.Telemetry;
using Microsoft.Win32;

namespace AcEvoBridge;

/// <summary>Ce que l'icône montre, rédigé dans la langue choisie. AssignRemainingS : null si l'assistant d'assignation est arrêté.</summary>
internal sealed record BridgeSummary(
    bool Demo, GameStatus Status, string? Car, bool Foreground, bool CommandsEnabled, int? AssignRemainingS, int Clients, ProblemNote? LastProblem)
{
    /// <summary>Une seule cause, la première vraie.</summary>
    public string State(TrayText text) => text.State(Status, Car, Foreground, CommandsEnabled);

    public string? Assign(TrayText text) => AssignRemainingS is { } s ? text.Assign(s) : null;

    public string Problem(TrayText text) => LastProblem is { } note ? string.Format(text.LastProblem, text.Problem(note)) : text.NoProblem;

    public bool Ready => Status == GameStatus.Driving && Foreground && CommandsEnabled;

    /// <summary>Texte au survol ; Windows en accepte 127 caractères.</summary>
    public string Tooltip(TrayText text)
    {
        var tooltip = $"AcEvoDeck{(Demo ? text.Demo : "")}\n{Assign(text) ?? State(text)}\n{(Clients == 0 ? text.NotConnected : text.Connected)}";
        return tooltip.Length <= 127 ? tooltip : tooltip[..126] + "…";
    }
}

/// <summary>Icône près de l'horloge, sur son propre thread. Elle n'envoie jamais de commande.</summary>
internal sealed class Tray : IDisposable
{
    internal sealed record Commands(
        Func<BridgeSummary> Summary, Action StopAssign, Action OpenConfig, Action OpenLog, AutoStart AutoStart, Action Quit, Action SessionEnding, Action<string> Log,
        TrayText? Text = null);

    private readonly Commands _commands;
    private readonly Thread _thread;
    private readonly ManualResetEventSlim _ready = new();
    private ApplicationContext? _context;
    private Control? _invoker;

    public Tray(Commands commands)
    {
        _commands = commands;
        _thread = new Thread(Run) { IsBackground = true, Name = "Icône" };
        _thread.SetApartmentState(ApartmentState.STA);
        _thread.Start();
        _ready.Wait(TimeSpan.FromSeconds(5));
    }

    private void Run()
    {
        try
        {
            Application.EnableVisualStyles();
            using var invoker = new Control();
            invoker.CreateControl();
            _ = invoker.Handle;
            using var context = new ApplicationContext();
            _invoker = invoker;
            _context = context;

            using var view = new TrayView(_commands);
            SessionEndingEventHandler ending = (_, _) => _commands.SessionEnding();
            SystemEvents.SessionEnding += ending;
            _ready.Set();
            Application.Run(context);
            SystemEvents.SessionEnding -= ending;
        }
        catch (Exception exception)
        {
            _commands.Log($"Icône indisponible, le bridge continue sans elle : {exception.Message}");
        }
        finally
        {
            _ready.Set();
        }
    }

    public void Dispose()
    {
        try
        {
            _invoker?.BeginInvoke(() => _context?.ExitThread());
        }
        catch (InvalidOperationException)
        {
            // L'icône est déjà fermée.
        }

        _thread.Join(TimeSpan.FromSeconds(2));
    }
}

/// <summary>L'icône et son menu, rafraîchis chaque seconde.</summary>
internal sealed class TrayView : IDisposable
{
    private readonly Tray.Commands _commands;
    private readonly TrayText _text;
    private readonly NotifyIcon _icon = new();
    private readonly System.Windows.Forms.Timer _timer = new() { Interval = 1000 };
    private readonly ToolStripMenuItem _autoStart;
    private Color _color;

    public ContextMenuStrip Menu { get; } = new();
    public ToolStripMenuItem Version { get; } = new($"AcEvoDeck Bridge {BridgeHost.AppVersion}") { Enabled = false };
    public ToolStripMenuItem State { get; } = new() { Enabled = false };
    public ToolStripMenuItem Problem { get; } = new() { Enabled = false };
    public ToolStripMenuItem Assign { get; } = new();
    public ToolStripMenuItem AutoStartItem => _autoStart;

    public TrayView(Tray.Commands commands)
    {
        _commands = commands;
        _text = commands.Text ?? TrayText.Current;
        _autoStart = new ToolStripMenuItem(_text.StartWithWindows, null, (_, _) => ToggleAutoStart());
        Assign.Click += (_, _) => commands.StopAssign();
        Menu.Items.AddRange(
        [
            Version, State, Problem, Assign, new ToolStripSeparator(),
            new ToolStripMenuItem(_text.OpenConfig, null, (_, _) => Try(commands.OpenConfig)),
            new ToolStripMenuItem(_text.OpenLog, null, (_, _) => Try(commands.OpenLog)),
            _autoStart, new ToolStripSeparator(),
            new ToolStripMenuItem(_text.Quit, null, (_, _) => commands.Quit()),
        ]);
        Menu.Opening += (_, _) =>
        {
            Refresh();
            Try(() => _autoStart.Checked = commands.AutoStart.Enabled);
        };
        _icon.ContextMenuStrip = Menu;
        Refresh();
        _icon.Visible = true;
        _timer.Tick += (_, _) => Refresh();
        _timer.Start();
    }

    public void Refresh()
    {
        var summary = _commands.Summary();
        State.Text = (summary.Demo ? _text.DemoPrefix : "") + summary.State(_text);
        Problem.Text = summary.Problem(_text);
        var assign = summary.Assign(_text);
        Assign.Visible = assign is not null;
        Assign.Text = _text.Code == "fr" ? $"{assign} : {_text.Stop}" : $"{assign}: {_text.Stop}";
        _icon.Text = summary.Tooltip(_text);

        // Violet : assistant actif. Vert : prêt. Orange : jeu lancé, commandes refusées. Gris : jeu fermé.
        var color = assign is not null ? Color.MediumOrchid
            : summary.Ready ? Color.LimeGreen
            : summary.Status == GameStatus.Closed ? Color.Gray
            : Color.Orange;
        if (color != _color)
        {
            _color = color;
            var old = _icon.Icon;
            _icon.Icon = Disc(color);
            old?.Dispose();
        }
    }

    private void ToggleAutoStart() => Try(() =>
    {
        var enabled = !_commands.AutoStart.Enabled;
        _commands.AutoStart.Enabled = enabled;
        _autoStart.Checked = enabled;
        _commands.Log(enabled ? "Lancement avec Windows : activé par le joueur." : "Lancement avec Windows : désactivé par le joueur.");
    });

    private void Try(Action action)
    {
        try
        {
            action();
        }
        catch (Exception exception)
        {
            _commands.Log($"Icône : {exception.Message}");
        }
    }

    /// <summary>Simple pastille de couleur, dessinée ici : aucun fichier d'image.</summary>
    private static Icon Disc(Color color)
    {
        using var bitmap = new Bitmap(32, 32);
        using (var graphics = Graphics.FromImage(bitmap))
        using (var brush = new SolidBrush(color))
        using (var pen = new Pen(Color.White, 3))
        {
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            graphics.FillEllipse(brush, 3, 3, 26, 26);
            graphics.DrawEllipse(pen, 3, 3, 26, 26);
        }

        var handle = bitmap.GetHicon();
        try
        {
            using var borrowed = Icon.FromHandle(handle);
            return (Icon)borrowed.Clone();
        }
        finally
        {
            DestroyIcon(handle);
        }
    }

    public void Dispose()
    {
        _timer.Dispose();
        _icon.Visible = false;
        _icon.Icon?.Dispose();
        _icon.Dispose();
        Menu.Dispose();
    }

    [DllImport("user32.dll")]
    private static extern bool DestroyIcon(IntPtr icon);
}
