using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace AcEvoBridge;

/// <summary>
/// Fenêtre d'accueil : le bridge est lancé, voici où le retrouver. La fermer la cache seulement.
/// Mesures données à 100 % d'affichage ; Windows Forms les agrandit selon l'écran.
/// </summary>
internal sealed class WelcomeWindow : Form
{
    private const int LogoSize = 72;
    private const int TextWidth = 310;
    private const int FullWidth = LogoSize + 16 + TextWidth;

    private readonly TrayText _text;

    public Label Title { get; }
    public Label Version { get; }
    public Label State { get; }
    public Label StreamDeck { get; }
    public Label Hint { get; }

    /// <summary>Cochée par le bridge, d'après l'inscription réelle : un échec d'écriture ne la coche pas.</summary>
    public CheckBox AutoStart { get; }
    public Button Ok { get; }

    public WelcomeWindow(TrayText text, Action toggleAutoStart)
    {
        _text = text;
        SuspendLayout();
        AutoScaleDimensions = new SizeF(96, 96);
        AutoScaleMode = AutoScaleMode.Dpi;
        Font = new Font("Segoe UI", 9.75f);
        base.Text = "AcEvoDeck Bridge";
        BackColor = SystemColors.Window;
        ForeColor = SystemColors.WindowText;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        Icon = LoadIcon(SystemInformation.IconSize.Width);

        Title = Line(text.Running, 28);
        Title.Font = TitleFont();
        Title.Margin = Padding.Empty;
        Version = Line($"Version {BridgeHost.AppVersion}", 20);
        Version.Margin = new Padding(2, 0, 0, 6);
        Version.ForeColor = SystemColors.GrayText;
        State = Line("", 20);
        StreamDeck = Line("", 20);
        Hint = new Label
        {
            Text = text.CloseHint, UseMnemonic = false, AutoSize = true, MaximumSize = new Size(FullWidth, 0), Margin = new Padding(0, 14, 0, 14),
        };
        AutoStart = new CheckBox
        {
            Text = text.StartWithWindows, AutoCheck = false, AutoSize = true, Anchor = AnchorStyles.Left, Margin = Padding.Empty,
        };
        AutoStart.Click += (_, _) => toggleAutoStart();
        Ok = new Button
        {
            Text = "OK", Size = new Size(88, 30), Anchor = AnchorStyles.Right, Margin = Padding.Empty, UseVisualStyleBackColor = true,
        };
        Ok.Click += (_, _) => Hide();
        AcceptButton = Ok;
        CancelButton = Ok; // Échap.

        var logo = new Logo
        {
            Image = LoadLogo(), SizeMode = PictureBoxSizeMode.Zoom, Size = new Size(LogoSize, LogoSize), Margin = new Padding(0, 6, 16, 0),
        };

        var layout = new TableLayoutPanel { AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, ColumnCount = 2, Location = new Point(22, 18) };
        layout.Controls.Add(logo, 0, 0);
        layout.SetRowSpan(logo, 4);
        Label[] lines = [Title, Version, State, StreamDeck];
        for (var row = 0; row < lines.Length; row++)
        {
            layout.Controls.Add(lines[row], 1, row);
        }

        layout.Controls.Add(Hint, 0, 4);
        layout.SetColumnSpan(Hint, 2);
        var bottom = new TableLayoutPanel
        {
            AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, ColumnCount = 2, Dock = DockStyle.Fill, Margin = Padding.Empty,
        };
        bottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        bottom.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        bottom.Controls.Add(AutoStart, 0, 0);
        bottom.Controls.Add(Ok, 1, 0);
        layout.Controls.Add(bottom, 0, 5);
        layout.SetColumnSpan(bottom, 2);

        Controls.Add(layout);
        Padding = new Padding(0, 0, 22, 18);
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;
        ActiveControl = Ok;
        ResumeLayout(true);
    }

    public void Refresh(BridgeSummary summary)
    {
        State.Text = (summary.Demo ? _text.DemoPrefix : "") + (summary.Assign(_text) ?? summary.State(_text));
        StreamDeck.Text = summary.Link(_text);
    }

    /// <summary>Montre la fenêtre, ou la ramène devant si elle est déjà ouverte.</summary>
    public void Present()
    {
        Show();
        if (WindowState == FormWindowState.Minimized)
        {
            WindowState = FormWindowState.Normal;
        }

        BringToFront();
        Activate();
    }

    /// <summary>Croix, Alt+F4 : cachée, jamais détruite, et le bridge continue. Seule la fin de la session Windows la ferme vraiment.</summary>
    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (e.CloseReason != CloseReason.WindowsShutDown)
        {
            e.Cancel = true;
            Hide();
        }

        base.OnFormClosing(e);
    }

    /// <summary>Écran à un autre agrandissement : Windows Forms change la police de la fenêtre, le titre la suit.</summary>
    protected override void OnFontChanged(EventArgs e)
    {
        base.OnFontChanged(e);
        if (Title is not null)
        {
            Title.Font = TitleFont();
        }
    }

    private Font TitleFont() => new("Segoe UI Semibold", Font.SizeInPoints * 4 / 3);

    /// <summary>Largeur fixe : la fenêtre ne bouge pas quand l'état change ; un nom trop long finit par « … ».</summary>
    private static Label Line(string text, int height) => new()
    {
        Text = text, UseMnemonic = false, AutoSize = false, AutoEllipsis = true, Size = new Size(TextWidth, height),
        Margin = new Padding(2, 0, 0, 0), TextAlign = ContentAlignment.MiddleLeft,
    };

    /// <summary>L'icône du programme, embarquée : elle se charge aussi depuis l'exécutable unique.</summary>
    private static Icon LoadIcon(int size)
    {
        using var stream = typeof(WelcomeWindow).Assembly.GetManifestResourceStream("AcEvoBridge.ico")!;
        return new Icon(stream, size, size);
    }

    private static Bitmap LoadLogo()
    {
        using var icon = LoadIcon(256);
        return icon.ToBitmap();
    }

    /// <summary>Image de 256 px réduite proprement, quel que soit l'agrandissement de l'écran.</summary>
    private sealed class Logo : PictureBox
    {
        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
            e.Graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
            base.OnPaint(e);
        }
    }
}
