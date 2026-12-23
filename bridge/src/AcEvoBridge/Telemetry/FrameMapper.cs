using System.Text;

namespace AcEvoBridge.Telemetry;

/// <summary>Traduit les structures de Kunos en GameFrame : unités du protocole, « inconnu » explicite.</summary>
internal static unsafe class FrameMapper
{
    private const double KpaPerPsi = 6.894757;
    private const int MaxPlausibleMs = 24 * 3600 * 1000;

    public static string? SharedMemoryVersion(SPageFileStaticEvo s) => Text(s.sm_version, 15);

    public static string? GameVersion(SPageFileStaticEvo s) => Text(s.ac_evo_version, 15);

    public static GameStatus MapStatus(int status) => status switch
    {
        1 => GameStatus.Replay,
        2 => GameStatus.Driving,
        3 => GameStatus.Paused,
        _ => GameStatus.Menu,
    };

    public static bool IsOtherCar(in SPageFileGraphicEvo g) =>
        (g.player_car_id_a | g.player_car_id_b) != 0
        && (g.focused_car_id_a | g.focused_car_id_b) != 0
        && (g.player_car_id_a != g.focused_car_id_a || g.player_car_id_b != g.focused_car_id_b);

    public static GameFrame Map(SPageFilePhysics p, SPageFileGraphicEvo g, SPageFileStaticEvo s, GameStatus status)
    {
        var frame = new GameFrame
        {
            Status = status,
            GameVersion = GameVersion(s),
            SharedMemoryVersion = SharedMemoryVersion(s),
            Online = s.is_online != 0,
            Track = Text(s.track, 33),
        };

        var model = Text(g.car_model, 33);
        if (status is GameStatus.Menu or GameStatus.Spectator || model is null)
        {
            return frame with { Status = model is null ? GameStatus.Menu : status };
        }

        return frame with
        {
            Car = new CarInfo(model, (int)g.max_gears, g.has_kers != 0),
            Telemetry = Telemetry(p, g),
            Readings = Readings(g),
            PerformanceModeName = Text(g.performance_mode_name, 33),
        };
    }

    private static TelemetryInfo Telemetry(SPageFilePhysics p, SPageFileGraphicEvo g) => new()
    {
        SpeedMps = Number(p.speedKmh / 3.6, 2),
        Gear = p.gear - 1, // Jeu : 0 = marche arrière, 1 = point mort, 2 = première.
        Rpm = g.rpm,
        MaxRpm = p.currentMaxRpm > 0 ? p.currentMaxRpm : null,
        RpmFraction = Number(g.rpm_percent, 3),
        ShiftUp = g.is_change_up_rpm != 0,
        ShiftDown = g.is_change_down_rpm != 0,
        RpmLimiter = g.is_rpm_limiter_on != 0,
        Ignition = g.is_ignition_on != 0,
        EngineRunning = g.is_engine_running != 0,
        StarterActive = p.starterEngineOn != 0,
        AutoPitLimiter = g.assists_state.auto_pit_limiter != 0,
        TcActive = g.tc_active != 0,
        AbsActive = g.abs_active != 0,
        EscActive = g.esc_active != 0,
        DrsAvailable = g.is_drs_available != 0,
        ErsChargeFraction = g.has_kers != 0 ? Optional(g.kers_charge_perc, 3) : null,
        InPitLane = g.is_in_pit_lane != 0,
        InPitBox = g.is_in_pit_box != 0,
        WaterC = g.water_temperature_c,
        Fuel = new FuelInfo(
            Number(g.fuel_liter_current_quantity, 2), Positive(g.max_fuel, 1), Number(g.fuel_liter_current_quantity_percent, 4),
            Positive(g.fuel_liter_per_lap, 3), g.laps_possible_with_fuel >= 0 ? Optional(g.laps_possible_with_fuel, 2) : null),
        Lap = Lap(g),
        Race = new RaceInfo(Count((int)g.current_pos), Count((int)g.total_drivers)),
        Tyres = [Tyre(g.tyre_lf), Tyre(g.tyre_rf), Tyre(g.tyre_lr), Tyre(g.tyre_rr)],
    };

    private static LapInfo Lap(in SPageFileGraphicEvo g)
    {
        var best = LapTime(g.best_laptime_ms);

        // Sans tour de référence, le jeu laisse l'écart à 0 : ce n'est pas un écart nul.
        int? delta = best is null && g.delta_time_ms == 0 || Math.Abs((long)g.delta_time_ms) > MaxPlausibleMs ? null : g.delta_time_ms;
        return new LapInfo(
            g.current_lap_time_ms is >= 0 and < MaxPlausibleMs ? g.current_lap_time_ms : null,
            LapTime(g.last_laptime_ms), best, LapTime(g.predicted_lap_time_ms), delta,
            g.is_valid_lap != 0, g.total_lap_count, Count(g.session_state.current_lap), Count(g.session_state.total_lap));
    }

    private static TyreInfo Tyre(in SMEvoTyreState t) => new(
        Number(t.tyre_temperature_c, 1), Number(t.tyre_pressure * KpaPerPsi, 1), Number(t.brake_temperature_c, 0),
        Optional(t.tyre_normalized_temperature_core, 3), Optional(t.tyre_normalized_pressure, 3), Optional(t.brake_normalized_temperature, 3));

    private static Dictionary<string, Reading> Readings(in SPageFileGraphicEvo g)
    {
        var readings = new Dictionary<string, Reading>
        {
            // L'allumage et le moteur se lisent dans le bloc principal.
            ["is_ignition_on"] = new(g.is_ignition_on),
            ["is_engine_running"] = new(g.is_engine_running),
        };

        foreach (var (name, get) in Electronics)
        {
            readings[name] = new Reading(
                Round(get(g.electronics)), Round(get(g.electronics_min_limit)), Round(get(g.electronics_max_limit)),
                get(g.electronics_is_modifiable) != 0);
        }

        foreach (var (name, get) in Instruments)
        {
            readings[name] = new Reading(get(g.instrumentation), get(g.instrumentation_min_limit), get(g.instrumentation_max_limit));
        }

        return readings;
    }

    private static readonly (string Name, Func<SMEvoElectronics, double> Get)[] Electronics =
    [
        ("tc_level", e => e.tc_level),
        ("tc_cut_level", e => e.tc_cut_level),
        ("abs_level", e => e.abs_level),
        ("esc_level", e => e.esc_level),
        ("ebb_level", e => e.ebb_level),
        ("brake_bias", e => e.brake_bias),
        ("engine_map_level", e => e.engine_map_level),
        ("ers_deployment_map", e => e.ers_deployment_map),
        ("ers_recharge_map", e => e.ers_recharge_map),
        ("is_ers_heat_charging_on", e => e.is_ers_heat_charging_on),
        ("is_ers_overtake_mode_on", e => e.is_ers_overtake_mode_on),
        ("is_drs_open", e => e.is_drs_open),
        ("diff_power_level", e => e.diff_power_level),
        ("diff_coast_level", e => e.diff_coast_level),
        ("is_pitlimiter_on", e => e.is_pitlimiter_on),
        ("active_performance_mode", e => e.active_performance_mode),
    ];

    private static readonly (string Name, Func<SMEvoInstrumentation, double> Get)[] Instruments =
    [
        ("main_light_stage", i => i.main_light_stage),
        ("wiper_level", i => i.wiper_level),
        ("rain_lights", i => i.rain_lights),
        ("direction_light_left", i => i.direction_light_left),
        ("direction_light_right", i => i.direction_light_right),
        ("flashing_lights", i => i.flashing_lights),
        ("warning_lights", i => i.warning_lights),
        ("are_headlights_visible", i => i.are_headlights_visible),
    ];

    private static double Round(double value) => Number(value, 4);

    private static double Number(double value, int digits) => double.IsFinite(value) ? Math.Round(value, digits) : 0;

    private static double? Optional(double value, int digits) => double.IsFinite(value) ? Math.Round(value, digits) : null;

    private static double? Positive(double value, int digits) => value > 0 ? Optional(value, digits) : null;

    private static int? Count(int value) => value > 0 ? value : null;

    private static int? LapTime(int ms) => ms is > 0 and < MaxPlausibleMs ? ms : null;

    private static string? Text(byte* chars, int length)
    {
        var bytes = new ReadOnlySpan<byte>(chars, length);
        var end = bytes.IndexOf((byte)0);
        var text = Encoding.UTF8.GetString(end < 0 ? bytes : bytes[..end]).Trim();
        return text.Length == 0 ? null : text;
    }
}
