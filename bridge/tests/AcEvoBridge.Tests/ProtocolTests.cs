using System.Collections.Concurrent;
using System.Net.WebSockets;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json.Nodes;
using AcEvoBridge.Controls;
using AcEvoBridge.Protocol;
using AcEvoBridge.Telemetry;

namespace AcEvoBridge.Tests;

public sealed class ExampleTests
{
    /// <summary>Touches des exemples : des contrôles avec et sans touche.</summary>
    private const string ExampleKeys = """
        { "keys": {
          "tc-": "Num/", "tc+": "Num*", "abs-": "End", "abs+": "Home", "lights+": "A", "ignition": "I", "starter": "J", "rainLights": "R", "hazards": "E",
          "cameraDriving": "F1", "cameraOnboardFree": "F2", "cameraTrack": "F3", "cameraHelicopter": "F5", "cameraOnboard": "F6"
        } }
        """;

    private static readonly BridgeConfig Config = BridgeConfig.Parse(ExampleKeys, _ => { });

    /// <summary>Les exemples du protocole viennent des relevés réels : le bridge doit calculer exactement les mêmes états.</summary>
    [Theory]
    [InlineData("gt3cup")]
    [InlineData("964")]
    [InlineData("sf25")]
    [InlineData("closed")]
    public void Les_controles_sont_ceux_des_exemples(string name)
    {
        var frame = name == "closed" ? GameFrame.Closed : new DemoSource(name).Read();
        AssertSame(Example($"{name}.controls.json"), JsonNode.Parse(Messages.Controls(frame, Config.KeyFor))!);
    }

    [Theory]
    [InlineData("gt3cup")]
    [InlineData("964")]
    [InlineData("sf25")]
    [InlineData("closed")]
    public void L_etat_a_les_champs_des_exemples(string name)
    {
        var frame = name == "closed" ? GameFrame.Closed : new DemoSource(name).Read();
        var state = JsonNode.Parse(Messages.WithSequence(Messages.StateBody(frame, true, true), 42))!;
        Assert.Equal(Shape(Example($"{name}.state.json")), Shape(state));
    }

    [Fact]
    public void L_assistant_est_visible_comme_dans_l_exemple()
    {
        var state = JsonNode.Parse(Messages.WithSequence(Messages.StateBody(GameFrame.Closed, true, true, 287), 42))!;
        Assert.Equal(287, state["assign"]!["remainingS"]!.GetValue<int>());
        Assert.Equal(Shape(Example("assign.state.json")), Shape(state));
    }

    [Fact]
    public void Les_demandes_des_exemples_sont_comprises() =>
        Assert.All(Example("requests.json").AsArray(), request => Assert.IsNotType<ClientMessage.Invalid>(ClientMessage.Parse(request!.ToJsonString())));

    [Fact]
    public void Les_reponses_aux_touches_sont_celles_des_exemples()
    {
        var config = new ConfigFile(Path.Combine(Path.GetTempPath(), "acevobridge-absent", "bridge.json"), _ => { }, readOnly: true);
        var keys = JsonNode.Parse(ExampleKeys)!["keys"]!;
        foreach (var slot in Catalog.All.SelectMany(c => c.Slots))
        {
            config.SetKey(slot, keys[slot]?.GetValue<string>() ?? "");
        }

        var editor = new KeyEditor(() => config.Current, (c, a) => config.Current.KeyFor(c, a), config.SetKey, _ => { });
        var requests = new ClientMessage.SetKey[]
        {
            new("k1", "pitLimiter", "toggle", false, "Ctrl+Shift+S"), new("k2", "drs", "toggle", false, "Ctrl+Maj+S"),
            new("k3", "drs", "toggle", true, null), new("k4", "tc", "increase", false, "Alt+F4"),
        };
        AssertSame(Example("keyResults.json"), new JsonArray(requests.Select(r => JsonNode.Parse(Messages.KeyResult(editor.Apply(r)))).ToArray()));
    }

    /// <summary>L'exemple garde sa propre version de bridge : seule la forme du message doit suivre.</summary>
    [Fact]
    public void L_accueil_est_celui_de_l_exemple()
    {
        var example = Example("hello.json");
        AssertSame(example, JsonNode.Parse(Messages.Hello(example["bridge"]!["version"]!.GetValue<string>(), demo: false))!);
        Assert.Equal(BridgeHost.AppVersion, JsonNode.Parse(Messages.Hello(BridgeHost.AppVersion, demo: false))!["bridge"]!["version"]!.GetValue<string>());
    }

    private static JsonNode Example(string file) => JsonNode.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "exemples", file)))!;

    private static void AssertSame(JsonNode expected, JsonNode actual) =>
        Assert.True(JsonNode.DeepEquals(expected, actual), $"Attendu :\n{expected}\n\nObtenu :\n{actual}");

    /// <summary>Noms et imbrication des champs, sans les valeurs.</summary>
    private static string Shape(JsonNode? node) => node switch
    {
        JsonObject o => "{" + string.Join(",", o.Select(p => p.Key + (p.Value is JsonObject or JsonArray ? Shape(p.Value) : ""))) + "}",
        JsonArray a => "[" + string.Join(",", a.Select(Shape)) + "]",
        _ => "",
    };
}

public sealed unsafe class FrameMapperTests
{
    [Fact]
    public void Tailles_des_structures()
    {
        Assert.Equal(800, Marshal.SizeOf<SPageFilePhysics>());
        Assert.Equal(4904, Marshal.SizeOf<SPageFileGraphicEvo>());
        Assert.Equal(208, Marshal.SizeOf<SPageFileStaticEvo>());
    }

    [Fact]
    public void Unites_et_donnees_inconnues()
    {
        var physics = new SPageFilePhysics { speedKmh = 180, gear = 0, currentMaxRpm = 8750 };
        var graphics = new SPageFileGraphicEvo { rpm = 7000, rpm_percent = float.NaN, laps_possible_with_fuel = -1, last_laptime_ms = -1, best_laptime_ms = int.MaxValue };
        graphics.tyre_rf.tyre_pressure = 26.5f;
        graphics.electronics.brake_bias = 0.56f;
        graphics.electronics_min_limit.brake_bias = 0.45f;
        graphics.electronics_max_limit.brake_bias = 0.6f;
        graphics.electronics_is_modifiable.brake_bias = 1;
        "Voiture"u8.CopyTo(new Span<byte>(graphics.car_model, 33));

        var frame = FrameMapper.Map(physics, graphics, default, GameStatus.Driving);
        var telemetry = frame.Telemetry!;
        Assert.Equal("Voiture", frame.Car!.Model);
        Assert.Equal((50.0, -1, 7000, 0.0), (telemetry.SpeedMps, telemetry.Gear, telemetry.Rpm, telemetry.RpmFraction));
        Assert.Equal(182.7, telemetry.Tyres[1].PressureKpa);
        Assert.Null(telemetry.Fuel.LapsRemaining);
        Assert.Null(telemetry.Lap.LastMs);
        Assert.Null(telemetry.Lap.BestMs);
        Assert.Null(telemetry.Lap.DeltaMs);
        Assert.Null(telemetry.Race.Position);
        Assert.Equal(new ControlState(Availability.Adjustable, 0.56, 0.45, 0.6, null), Capabilities.StateOf(Catalog.Find("brakeBias")!, frame));
    }

    [Fact]
    public void Sans_voiture_c_est_le_menu() =>
        Assert.Equal(GameStatus.Menu, FrameMapper.Map(default, default, default, GameStatus.Driving).Status);

    [Fact]
    public void Chaque_champ_du_catalogue_est_lu()
    {
        var graphics = new SPageFileGraphicEvo();
        graphics.car_model[0] = (byte)'X';
        var frame = FrameMapper.Map(default, graphics, default, GameStatus.Driving);
        Assert.All(Catalog.All.Where(c => c.Field is not null), c => Assert.Contains(c.Field!, frame.Readings.Keys));
    }
}

/// <summary>Bridge complet en démo, avec un vrai client WebSocket.</summary>
public sealed class HostTests : IDisposable
{
    private readonly DemoSource _demo = new();
    private readonly BridgeHost _host;
    private readonly ClientWebSocket _client = new();
    private readonly BlockingCollection<JsonNode> _messages = [];

    public HostTests()
    {
        var file = new ConfigFile(Path.Combine(Path.GetTempPath(), "acevobridge-absent", "bridge.json"), _ => { }, readOnly: true);
        _host = new BridgeHost(_demo, _demo, () => file.Current, _ => { }, port: 0, demo: _demo, saveKey: file.SetKey);
        Assert.True(_host.Start());
    }

    public void Dispose()
    {
        _client.Dispose();
        _host.Dispose();
    }

    [Fact]
    public async Task Accueil_puis_commandes()
    {
        await Connect(_client);
        Assert.Equal("hello", Next()["type"]!.GetValue<string>());
        var state = Next();
        Assert.Equal(("state", "driving"), (state["type"]!.GetValue<string>(), state["game"]!["status"]!.GetValue<string>()));
        Assert.Equal("controls", Next()["type"]!.GetValue<string>());

        await Send("""{"type":"command","id":"a","control":"tc","action":"increase"}""");
        var result = Wait("result");
        Assert.Equal(("a", "confirmed", 7), (result["id"]!.GetValue<string>(), result["outcome"]!.GetValue<string>(), result["value"]!.GetValue<int>()));

        await Send("""{"type":"demo","car":"964"}""");
        Wait("controls", m => m["car"]?.GetValue<string>().Contains("964") == true);
        await Send("""{"type":"command","id":"b","control":"abs","action":"increase"}""");
        Assert.Equal("fixed", Wait("result")["reason"]!.GetValue<string>());

        await Send("""{"type":"setCommandsEnabled","enabled":false}""");
        Wait("state", m => !m["commandsEnabled"]!.GetValue<bool>());
        await Send("""{"type":"command","id":"c","control":"lights","action":"next"}""");
        Assert.Equal("commandsDisabled", Wait("result")["reason"]!.GetValue<string>());

        await Send("""{"type":"ping"}""");
        Wait("pong");
    }

    [Theory]
    [InlineData("pas du json")]
    [InlineData("[]")]
    [InlineData("""{"type":"bidule"}""")]
    [InlineData("""{"type":"command","control":"tc","action":"increase"}""")]
    [InlineData("""{"type":"command","id":"x","control":3,"action":"increase"}""")]
    [InlineData("""{"type":"setCommandsEnabled"}""")]
    [InlineData("""{"type":"demo","status":"bidule"}""")]
    [InlineData("""{"type":"demo","car":"bidule"}""")]
    [InlineData("""{"type":"demo","wheel":{"control":"bidule","action":"increase"}}""")]
    [InlineData("""{"type":"command","id":"x","control":"tc","action":"set"}""")]
    [InlineData("""{"type":"setKey","id":"x","control":"tc","action":"increase"}""")]
    [InlineData("""{"type":"setKey","id":"x","control":"tc","action":"increase","key":5}""")]
    [InlineData("""{"type":"setKey","control":"tc","action":"increase","key":null}""")]
    [InlineData("""{"type":"setAssignMode"}""")]
    public async Task Un_message_fautif_donne_une_erreur_et_garde_la_connexion(string text)
    {
        await Connect(_client);
        await Send(text);
        Assert.Equal("badRequest", Wait("error")["code"]!.GetValue<string>());
        await Send("""{"type":"ping"}""");
        Wait("pong");
    }

    [Fact]
    public async Task Choisir_puis_effacer_une_touche()
    {
        await Connect(_client);
        await Send("""{"type":"setKey","id":"k","control":"drs","action":"toggle","key":{"code":"F13","ctrl":true}}""");
        Assert.Equal("Ctrl+F13", Wait("keyResult")["key"]!.GetValue<string>());
        Wait("controls", m => KeyOfDrs(m) == "Ctrl+F13");
        await Send("""{"type":"setKey","id":"k","control":"drs","action":"toggle","key":null}""");
        Wait("controls", m => KeyOfDrs(m) is null);

        static string? KeyOfDrs(JsonNode m) => m["items"]!.AsArray().Single(i => i!["id"]!.GetValue<string>() == "drs")!["keys"]!["toggle"]?.GetValue<string>();
    }

    [Fact]
    public async Task Valeur_cible_et_volant()
    {
        await Connect(_client);
        await Send("""{"type":"command","id":"s","control":"tc","action":"set","target":4}""");
        var result = Wait("result");
        Assert.Equal(("confirmed", 6, 4), (result["outcome"]!.GetValue<string>(), result["previous"]!.GetValue<int>(), result["value"]!.GetValue<int>()));
        await Send("""{"type":"demo","wheel":{"control":"tc","action":"increase"}}""");
        Wait("controls", m => m["items"]![0]!["value"]!.GetValue<int>() == 5);
    }

    [Fact]
    public async Task L_assistant_s_arrete_avec_son_client()
    {
        _demo.Status = GameStatus.Menu;
        using var second = new ClientWebSocket();
        await Connect(_client);
        Assert.Null(Wait("state")["assign"]);
        await second.ConnectAsync(new Uri($"ws://127.0.0.1:{_host.Port}/"), default);
        await second.SendAsync(Encoding.UTF8.GetBytes("""{"type":"setAssignMode","enabled":true}"""), WebSocketMessageType.Text, true, default);
        Wait("state", m => m["assign"] is not null); // Visible par tous.
        await Send("""{"type":"command","id":"a","control":"drs","action":"toggle"}""");
        Assert.Equal("sent", Wait("result")["outcome"]!.GetValue<string>());
        second.Abort();
        Wait("state", m => m["assign"] is null);
        await Send("""{"type":"command","id":"b","control":"drs","action":"toggle"}""");
        Assert.Equal("notDriving", Wait("result")["reason"]!.GetValue<string>());

        await Send("""{"type":"setAssignMode","enabled":true}""");
        Wait("state", m => m["assign"] is not null);
        await Send("""{"type":"setAssignMode","enabled":false}""");
        Wait("state", m => m["assign"] is null);
    }

    [Fact]
    public async Task Une_deconnexion_relache_le_maintien()
    {
        await Connect(_client);
        await Send("""{"type":"command","id":"a","control":"flash","action":"press"}""");
        Assert.Equal("sent", Wait("result")["outcome"]!.GetValue<string>());
        Assert.Equal(1, _demo.Read().Readings["flashing_lights"].Value);
        _client.Abort();
        Assert.True(SpinWait.SpinUntil(() => _demo.Read().Readings["flashing_lights"].Value == 0, 3000));
    }

    [Fact]
    public async Task Un_navigateur_est_refuse()
    {
        using var browser = new ClientWebSocket();
        browser.Options.SetRequestHeader("Origin", "https://exemple.test");
        await Assert.ThrowsAsync<WebSocketException>(() => browser.ConnectAsync(new Uri($"ws://127.0.0.1:{_host.Port}/"), default));
    }

    [Fact]
    public void Un_second_bridge_sur_le_meme_port_s_arrete()
    {
        using var second = new BridgeHost(new DemoSource(), new DemoSource(), () => new BridgeConfig(), _ => { }, _host.Port);
        Assert.False(second.Start());
    }

    private async Task Connect(ClientWebSocket client)
    {
        await client.ConnectAsync(new Uri($"ws://127.0.0.1:{_host.Port}/"), default);
        _ = Task.Run(async () =>
        {
            var buffer = new byte[65536];
            var text = new StringBuilder();
            try
            {
                while (true)
                {
                    var part = await client.ReceiveAsync(buffer.AsMemory(), default);
                    text.Append(Encoding.UTF8.GetString(buffer, 0, part.Count));
                    if (part.EndOfMessage)
                    {
                        _messages.Add(JsonNode.Parse(text.ToString())!);
                        text.Clear();
                    }
                }
            }
            catch (Exception exception) when (exception is WebSocketException or ObjectDisposedException or OperationCanceledException)
            {
            }
        });
    }

    private Task Send(string text) => _client.SendAsync(Encoding.UTF8.GetBytes(text), WebSocketMessageType.Text, true, default);

    private JsonNode Next()
    {
        Assert.True(_messages.TryTake(out var message, TimeSpan.FromSeconds(5)), "Aucun message reçu.");
        return message;
    }

    private JsonNode Wait(string type, Func<JsonNode, bool>? accept = null)
    {
        for (var i = 0; i < 200; i++)
        {
            var message = Next();
            if (message["type"]!.GetValue<string>() == type && (accept is null || accept(message)))
            {
                return message;
            }
        }

        throw new TimeoutException($"Message « {type} » non reçu.");
    }
}
