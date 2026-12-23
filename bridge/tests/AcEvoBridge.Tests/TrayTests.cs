using System.Windows.Forms;
using AcEvoBridge.Telemetry;

namespace AcEvoBridge.Tests;

/// <summary>Icône, lancement avec Windows et fenêtre d'accueil. Le registre n'est jamais touché.</summary>
public sealed class TrayTests
{
    private static readonly BridgeSummary Ready = new(false, GameStatus.Driving, "Ferrari SF25", true, true, null, 1, null);

    [Fact]
    public void Une_seule_cause_dans_l_ordre()
    {
        var fr = TrayText.French;
        Assert.Equal("Prêt : Ferrari SF25", Ready.State(fr));
        Assert.Equal("Commandes coupées", (Ready with { CommandsEnabled = false }).State(fr));
        Assert.Equal("ACE n'est pas au premier plan", (Ready with { CommandsEnabled = false, Foreground = false }).State(fr));
        Assert.Equal("Pause", (Ready with { Status = GameStatus.Paused, Foreground = false }).State(fr));
        Assert.Equal("ASSIGNATION, encore 4:05", (Ready with { AssignRemainingS = 245 }).Assign(fr));
        Assert.Contains("DÉMO", (Ready with { Demo = true }).Tooltip(fr));
        Assert.Equal(127, (Ready with { Car = new string('x', 300) }).Tooltip(fr).Length);
        Assert.Equal(127, (Ready with { Car = new string('x', 300) }).Tooltip(TrayText.English).Length);
    }

    [Fact]
    public void Lancer_avec_Windows_est_decoche_puis_vise_cet_exemplaire()
    {
        var entry = new MemoryRunEntry();
        var autoStart = new AutoStart(entry, @"C:\Mes jeux\AcEvoBridge.exe");
        Assert.False(autoStart.Enabled);
        autoStart.Enabled = true;
        Assert.Equal("\"C:\\Mes jeux\\AcEvoBridge.exe\" --background", entry.Command);
        Assert.True(autoStart.Enabled);
        Assert.False(new AutoStart(entry, @"D:\ailleurs\AcEvoBridge.exe").Enabled);
        autoStart.Enabled = false;
        Assert.Null(entry.Command);
    }

    [Fact]
    public void Seule_l_inscription_de_la_0_2_4_de_cet_exemplaire_est_mise_a_jour()
    {
        const string exe = @"C:\jeux\AcEvoBridge.exe";
        var entry = new MemoryRunEntry();
        var autoStart = new AutoStart(entry, exe);
        Assert.False(autoStart.Upgrade());
        Assert.Null(entry.Command);

        entry.Command = "\"D:\\ailleurs\\AcEvoBridge.exe\"";
        Assert.False(autoStart.Upgrade());
        Assert.Equal("\"D:\\ailleurs\\AcEvoBridge.exe\"", entry.Command);

        entry.Command = $"\"{exe}\"";
        Assert.True(autoStart.Upgrade());
        Assert.Equal($"\"{exe}\" --background", entry.Command);
        Assert.True(autoStart.Enabled);
        Assert.False(autoStart.Upgrade());
    }

    [Fact]
    public void Une_inscription_de_la_0_2_4_reste_cochee_et_se_decoche()
    {
        var entry = new MemoryRunEntry { Command = "\"C:\\Mes jeux\\AcEvoBridge.exe\"" };
        var autoStart = new AutoStart(entry, @"c:\mes jeux\AcEvoBridge.exe");
        Assert.True(autoStart.Enabled);
        Assert.Equal("\"C:\\Mes jeux\\AcEvoBridge.exe\"", entry.Command); // La lire n'écrit rien.
        Assert.False(new AutoStart(entry, @"D:\ailleurs\AcEvoBridge.exe").Enabled);
        autoStart.Enabled = false;
        Assert.Null(entry.Command);
    }

    [Fact]
    public void L_option_background_est_celle_de_l_inscription()
    {
        Assert.False(Options.Parse([]).Background);
        Assert.True(Options.Parse(["--background"]).Background);
        Assert.Contains(AutoStart.BackgroundOption, ConsoleText.French.Usage);
        Assert.Contains(AutoStart.BackgroundOption, ConsoleText.English.Usage);
    }

    [Fact]
    public void Le_second_exemplaire_reveille_le_premier()
    {
        var name = $@"Local\AcEvoDeckBridge.Tests.{Guid.NewGuid():N}";
        using var shown = new SemaphoreSlim(0);
        using (var first = SingleInstance.Open(name)!)
        {
            Assert.True(first.IsFirst);
            using (var second = SingleInstance.Open(name)!)
            {
                Assert.False(second.IsFirst);
                second.AskToShow(); // Avant que l'icône soit prête : la demande attend.
            }

            first.Listen(() => shown.Release());
            Assert.True(shown.Wait(5000));

            using (var third = SingleInstance.Open(name)!)
            {
                third.AskToShow();
            }

            Assert.True(shown.Wait(5000));
        }

        using var next = SingleInstance.Open(name)!;
        Assert.True(next.IsFirst); // Le premier fermé, la place est libre.
    }

    [Fact]
    public void Une_demo_ou_un_autre_reglage_ne_reveille_pas_le_vrai_bridge()
    {
        static string Name(params string[] args) => SingleInstance.NameFor(Options.Parse(args));

        var real = Name("--config", @"C:\a\bridge.json");
        Assert.Equal(real, Name("--config", @"c:\A\x\..\bridge.json", "--console", "--background"));
        string[] others =
        [
            Name("--config", @"C:\a\bridge.json", "--demo"), Name("--config", @"C:\a\bridge.json", "--port", "18800"), Name("--config", @"C:\b\bridge.json"),
        ];
        Assert.DoesNotContain(real, others);
        Assert.Equal(3, others.Distinct().Count());
        Assert.StartsWith(@"Local\", real);
    }

    /// <summary>Jamais affichée ici : seulement créée, pour ne rien ouvrir à l'écran pendant les tests.</summary>
    [Fact]
    public void Fermer_la_fenetre_d_accueil_la_garde_et_ne_quitte_pas() => OnSta(() =>
    {
        foreach (var text in new[] { TrayText.French, TrayText.English })
        {
            var calls = new List<string>();
            var entry = new MemoryRunEntry { Command = "\"x.exe\"" };
            using var view = new TrayView(new Tray.Commands(
                () => Ready with { Demo = true, Clients = 0 }, () => { }, () => { }, () => { },
                new AutoStart(entry, "x.exe"), () => calls.Add("quit"), () => { }, _ => { }, text));
            var window = view.Window;
            _ = window.Handle;
            window.Close();
            Assert.False(window.IsDisposed);
            Assert.False(window.Visible);
            Assert.Empty(calls);

            Assert.Same(window.Ok, window.AcceptButton);
            Assert.Same(window.Ok, window.CancelButton);
            Assert.Equal(text.Running, window.Title.Text);
            Assert.Equal($"Version {BridgeHost.AppVersion}", window.Version.Text);
            Assert.Equal(text.DemoPrefix + Ready.State(text), window.State.Text);
            Assert.Equal(text.NotConnected, window.StreamDeck.Text);
            Assert.Equal(text.CloseHint, window.Hint.Text);
            Assert.Equal(text.StartWithWindows, window.AutoStart.Text);
            foreach (var label in new[] { window.Title, window.Version, window.State, window.StreamDeck })
            {
                Assert.True(label.PreferredWidth <= label.Width, label.Text);
            }
        }

        Assert.Equal("AcEvoDeck Bridge is running", TrayText.English.Running);
        Assert.Equal("AcEvoDeck Bridge est lancé", TrayText.French.Running);
    });

    [Fact]
    public void Le_menu_suit_l_etat_et_ses_actions_marchent() => OnSta(CheckMenu);

    private static void OnSta(Action check)
    {
        Exception? failure = null;
        var thread = new Thread(() =>
        {
            try
            {
                check();
            }
            catch (Exception exception)
            {
                failure = exception;
            }
        });
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        thread.Join();
        Assert.Null(failure);
    }

    private static void CheckMenu()
    {
        var summary = Ready with { AssignRemainingS = 60, LastProblem = new ProblemNote("drs", Controls.Outcome.Rejected, "offlineOnly", new DateTime(2026, 12, 15, 12, 0, 0), true) };
        var entry = new MemoryRunEntry();
        var calls = new List<string>();
        using var view = new TrayView(new Tray.Commands(
            () => summary, () => calls.Add("assign"), () => calls.Add("config"), () => throw new FileNotFoundException("absent"),
            new AutoStart(entry, "x.exe"), () => calls.Add("quit"), () => { }, calls.Add, TrayText.French));

        Assert.Equal("Dernier refus, 12:00 DRS : refusé, hors ligne seulement", view.Problem.Text);
        Assert.Equal($"AcEvoDeck Bridge {BridgeHost.AppVersion}", view.Version.Text);
        Assert.Equal("Lancer avec Windows", view.AutoStartItem.Text);
        Assert.False(view.AutoStartItem.Checked);
        foreach (var item in view.Menu.Items.OfType<ToolStripMenuItem>().Where(i => i.Enabled && i != view.ShowItem).ToList())
        {
            item.PerformClick();
        }

        // Le journal suit la langue de Windows : français ici, anglais sur l'intégration continue.
        Assert.Equal(["assign", "config", ConsoleText.Current.IconError("absent"), ConsoleText.Current.AutoStartChanged(true), "quit"], calls);
        Assert.NotNull(entry.Command);
        Assert.True(view.AutoStartItem.Checked);
        Assert.True(view.Window.AutoStart.Checked); // La même case, au même état.
        Assert.Equal("Afficher la fenêtre", view.ShowItem.Text);

        summary = Ready with { Status = GameStatus.Closed };
        view.Refresh();
        Assert.Equal(("Jeu fermé", "Aucun refus"), (view.State.Text, view.Problem.Text));
        Assert.False(view.Assign.Available);
    }
}
