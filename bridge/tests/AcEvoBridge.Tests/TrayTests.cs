using AcEvoBridge.Telemetry;

namespace AcEvoBridge.Tests;

/// <summary>Icône et lancement avec Windows. Le registre n'est jamais touché.</summary>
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
        Assert.Equal("\"C:\\Mes jeux\\AcEvoBridge.exe\"", entry.Command);
        Assert.True(autoStart.Enabled);
        Assert.False(new AutoStart(entry, @"D:\ailleurs\AcEvoBridge.exe").Enabled);
        autoStart.Enabled = false;
        Assert.Null(entry.Command);
    }

    [Fact]
    public void Le_menu_suit_l_etat_et_ses_actions_marchent()
    {
        Exception? failure = null;
        var thread = new Thread(() =>
        {
            try
            {
                CheckMenu();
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
        foreach (var item in view.Menu.Items.OfType<System.Windows.Forms.ToolStripMenuItem>().Where(i => i.Enabled).ToList())
        {
            item.PerformClick();
        }

        // Le journal suit la langue de Windows : français ici, anglais sur l'intégration continue.
        Assert.Equal(["assign", "config", ConsoleText.Current.IconError("absent"), ConsoleText.Current.AutoStartChanged(true), "quit"], calls);
        Assert.NotNull(entry.Command);
        Assert.True(view.AutoStartItem.Checked);

        summary = Ready with { Status = GameStatus.Closed };
        view.Refresh();
        Assert.Equal(("Jeu fermé", "Aucun refus"), (view.State.Text, view.Problem.Text));
        Assert.False(view.Assign.Available);
    }
}
