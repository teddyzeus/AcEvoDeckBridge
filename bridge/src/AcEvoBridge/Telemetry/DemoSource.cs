using AcEvoBridge.Controls;

namespace AcEvoBridge.Telemetry;

/// <summary>Une voiture factice. Réglages et instruments : relevés réels du 2026-12-13, ACE 0.10.1.
/// <see cref="ModeNames"/> : nom de chaque mode de performance, rangé par valeur comme dans le jeu (0 = le plus offensif).</summary>
internal sealed record DemoCar(
    string Id, string Model, int Gears, bool HasErs, int MaxRpm, double TopSpeedMps, double Fuel, double Tank, bool EngineRunning,
    string[]? ModeNames, Dictionary<string, Reading> Readings);

/// <summary>Jeu factice : trois voitures qui roulent et réagissent aux commandes. N'envoie jamais de touche.</summary>
internal sealed class DemoSource : ITelemetrySource, IGameControls
{
    private const double LapSeconds = 62;
    private const double LitersPerLap = 2.6;

    /// <summary>
    /// Modes de la SF25 en démo. Relevé réel : « PUSH » à 0, la valeur la plus offensive (le jeu range ses modes du plus
    /// offensif au plus doux : SPORT+ 0, SPORT 1, NORMAL 2 sur une voiture de route, suivi du 2026-12-19). Les noms 1 à 5
    /// sont inventés pour la démo, dans le même sens.
    /// </summary>
    internal static readonly string[] Sf25ModeNames = ["PUSH", "RACE", "BALANCE", "CHARGE", "SAVE", "SAFETY"];

    private static readonly DemoCar[] Cars =
    [
        new("gt3cup", "Porsche 911 GT3 Cup (992)", 6, false, 8750, 72, 42.5, 100, true, null, new()
        {
            ["tc_level"] = new(6, 0, 12, true), ["abs_level"] = new(5, 0, 11, true), ["brake_bias"] = new(0.56, 0.45, 0.6, true),
            ["main_light_stage"] = new(0, 0, 2), ["wiper_level"] = new(0, 0, 3), ["rain_lights"] = new(0, 0, 1),
            ["direction_light_left"] = new(0, 0, 1), ["direction_light_right"] = new(0, 0, 1), ["flashing_lights"] = new(0, 0, 1), ["warning_lights"] = new(0, 0, 1),
        }),
        new("964", "Porsche 911 Turbo 3.6 (964)", 5, false, 6600, 74, 92, 92, false, null, new()
        {
            ["abs_level"] = new(1, 1, 1), ["brake_bias"] = new(0.63, 0, 1), ["diff_power_level"] = new(10), ["diff_coast_level"] = new(-7),
            ["main_light_stage"] = new(0, 0, 2), ["wiper_level"] = new(0, 0, 4), ["rain_lights"] = new(0, 0, 1),
            ["direction_light_left"] = new(0, 0, 1), ["direction_light_right"] = new(0, 0, 1), ["flashing_lights"] = new(0, 0, 1), ["warning_lights"] = new(0, 0, 1),
        }),
        new("sf25", "Ferrari SF25", 8, true, 13000, 92, 60, 110, true, Sf25ModeNames, new()
        {
            ["ebb_level"] = new(2, 0, 4, true), ["brake_bias"] = new(0.55, 0.5, 0.7, true), ["engine_map_level"] = new(0, 0, 11, true),
            ["ers_deployment_map"] = new(0, 0, 5, true), ["ers_recharge_map"] = new(0.01, 0, 1, true), ["is_ers_heat_charging_on"] = new(1, 0, 1, true),
            ["is_drs_open"] = new(0, 0, 1, true), ["diff_power_level"] = new(20, 0, 50, true), ["diff_coast_level"] = new(25, 0, 50, true),
            ["active_performance_mode"] = new(0, 0, 5, true), ["wiper_level"] = new(0, 0, -1), ["rain_lights"] = new(0, 0, 1),
        }),
    ];

    /// <summary>Pas d'un appui ; 1 pour les autres.</summary>
    private static readonly Dictionary<string, double> Steps = new() { ["brake_bias"] = 0.002, ["ers_recharge_map"] = 0.05 };

    private readonly object _sync = new();
    private readonly Func<long> _clock;
    private DemoCar _car = Cars[0];
    private Dictionary<string, double> _values = [];
    private GameStatus _status = GameStatus.Driving;
    private bool _foreground = true;
    private bool _online;
    private bool _starter;
    private long _last;
    private double _time;
    private double _speed;
    private double _fuel;
    private int _laps;
    private int? _lastLapMs;
    private int? _bestLapMs;

    public DemoSource(string car = "gt3cup", Func<long>? clock = null)
    {
        _clock = clock ?? (() => Environment.TickCount64);
        _last = _clock();
        if (!SelectCar(car))
        {
            throw new ArgumentException(ConsoleText.Current.UnknownDemoCar(car));
        }
    }

    public bool IsGameForeground
    {
        get { lock (_sync) { return _foreground && _status is not GameStatus.Closed; } }
        set { lock (_sync) { _foreground = value; } }
    }

    public GameStatus Status
    {
        get { lock (_sync) { return _status; } }
        set { lock (_sync) { _status = value; } }
    }

    public bool Online
    {
        get { lock (_sync) { return _online; } }
        set { lock (_sync) { _online = value; } }
    }

    public bool SelectCar(string id)
    {
        var car = Array.Find(Cars, c => c.Id == id);
        if (car is null)
        {
            return false;
        }

        lock (_sync)
        {
            _car = car;
            _values = car.Readings.ToDictionary(r => r.Key, r => r.Value.Value);
            _values["is_ignition_on"] = _values["is_engine_running"] = car.EngineRunning ? 1 : 0;
            _starter = false;
            _time = 0;
            _speed = 0;
            _fuel = car.Fuel;
            _laps = 0;
            _lastLapMs = _bestLapMs = null;
        }

        return true;
    }

    // ------------------------------------------------------------ commandes

    public void Down(ControlDef control, string action, KeyChord chord)
    {
        lock (_sync)
        {
            if (_status != GameStatus.Driving)
            {
                return; // Assistant d'assignation : la frappe va au menu, la voiture ne change pas.
            }

            switch (control.Id)
            {
                case "ignition":
                    Set("is_ignition_on", !IsOn("is_ignition_on"));
                    if (!IsOn("is_ignition_on"))
                    {
                        Set("is_engine_running", false);
                    }

                    break;
                case "starter":
                    _starter = true;
                    Set("is_engine_running", IsOn("is_engine_running") || IsOn("is_ignition_on"));
                    break;
                case "flash" or "ersOvertake":
                    Set(control.Field!, true);
                    break;
                case "indicatorLeft" or "indicatorRight":
                    var on = !IsOn(control.Field!);
                    Set("direction_light_left", on && control.Id == "indicatorLeft");
                    Set("direction_light_right", on && control.Id == "indicatorRight");
                    break;
                default:
                    if (control.Field is null)
                    {
                        break;
                    }

                    if (control.HasTwoKeys)
                    {
                        Step(control.Field, action == Actions.Decrease ? -1 : 1);
                    }
                    else
                    {
                        Set(control.Field, !IsOn(control.Field));
                    }

                    break;
            }
        }
    }

    /// <summary>Imite un changement fait au volant : il ne passe ni par les garde-fous ni par les commandes.</summary>
    public void TurnWheel(ControlDef control, string action)
    {
        var none = new KeyChord("volant", default, []);
        Down(control, action, none);
        Up(control, action, none);
    }

    public void Up(ControlDef control, string action, KeyChord chord)
    {
        lock (_sync)
        {
            if (control.Id == "starter")
            {
                _starter = false;
            }
            else if (control.Id is "flash" or "ersOvertake")
            {
                Set(control.Field!, false);
            }
        }
    }

    private bool IsOn(string field) => _values.GetValueOrDefault(field) != 0;

    private void Set(string field, bool on) => _values[field] = on ? 1 : 0;

    /// <summary>S'arrête aux bornes : les feux factices ne bouclent pas, ce qui montre le retour par « - ».</summary>
    private void Step(string field, int direction)
    {
        var limits = _car.Readings.GetValueOrDefault(field) ?? new Reading(0);
        var value = _values.GetValueOrDefault(field) + direction * Steps.GetValueOrDefault(field, 1);
        _values[field] = Math.Round(Math.Clamp(value, limits.Min, Math.Max(limits.Min, limits.Max)), 4);
    }

    // ------------------------------------------------------------ lecture

    public GameFrame Read()
    {
        lock (_sync)
        {
            var now = _clock();
            var elapsed = Math.Clamp((now - _last) / 1000.0, 0, 0.5);
            _last = now;

            var frame = new GameFrame { Status = _status };
            if (_status == GameStatus.Closed)
            {
                return frame;
            }

            frame = frame with { GameVersion = "0.10.1", SharedMemoryVersion = _status == GameStatus.Unsupported ? "9.9" : "1.0" };
            if (_status == GameStatus.Unsupported)
            {
                return frame;
            }

            frame = frame with { Online = _online, Track = "Eifel" };
            if (_status is GameStatus.Menu or GameStatus.Spectator)
            {
                return frame;
            }

            if (_status == GameStatus.Driving)
            {
                Drive(elapsed);
            }

            return frame with
            {
                Car = new CarInfo(_car.Model, _car.Gears, _car.HasErs),
                Telemetry = Telemetry(),
                Readings = Readings(),
                PerformanceModeName = ModeName(),
            };
        }
    }

    /// <summary>Nom du mode de performance actif : il suit la valeur, comme dans le jeu.</summary>
    private string? ModeName()
    {
        if (_car.ModeNames is not { Length: > 0 } names)
        {
            return null;
        }

        var index = (int)Math.Round(_values.GetValueOrDefault("active_performance_mode"));
        return names[Math.Clamp(index, 0, names.Length - 1)];
    }

    private Dictionary<string, Reading> Readings()
    {
        // Tous les champs existent toujours dans le jeu : ceux que la voiture n'a pas valent 0 partout.
        var readings = new Dictionary<string, Reading>();
        foreach (var field in Catalog.All.Select(c => c.Field).OfType<string>())
        {
            var limits = _car.Readings.GetValueOrDefault(field) ?? new Reading(0);
            readings[field] = limits with { Value = _values.GetValueOrDefault(field) };
        }

        return readings;
    }

    /// <summary>Un tour factice : la vitesse monte et descend quatre fois par tour.</summary>
    private void Drive(double elapsed)
    {
        var running = IsOn("is_engine_running");
        _time += running ? elapsed : 0;
        var wave = 0.5 - 0.5 * Math.Cos(2 * Math.PI * 4 * _time / LapSeconds);
        var target = running ? _car.TopSpeedMps * (0.18 + 0.78 * wave) : 0;
        target = IsOn("is_pitlimiter_on") ? Math.Min(target, 80 / 3.6) : target;
        _speed += Math.Clamp(target - _speed, -40 * elapsed, 18 * elapsed);
        if (!running)
        {
            return;
        }

        _fuel = Math.Max(0, _fuel - LitersPerLap * elapsed / LapSeconds);
        if (_time < LapSeconds + 0.4 * Math.Sin(_laps))
        {
            return;
        }

        _lastLapMs = (int)(_time * 1000);
        _bestLapMs = Math.Min(_bestLapMs ?? int.MaxValue, _lastLapMs.Value);
        _laps++;
        _time = 0;
    }

    private TelemetryInfo Telemetry()
    {
        var running = IsOn("is_engine_running");
        var band = _car.TopSpeedMps / _car.Gears;
        var gear = _speed < 0.5 ? (running ? 1 : 0) : Math.Min(_car.Gears, 1 + (int)(_speed / band));
        var inGear = gear == 0 ? 0 : Math.Clamp((_speed - (gear - 1) * band) / band, 0, 1);

        // Chaque rapport couvre la plage 55 % à 100 % du régime ; le premier part du ralenti.
        var fraction = !running ? 0 : gear <= 1 ? 0.15 + 0.85 * inGear : 0.55 + 0.45 * inGear;
        var braking = Math.Sin(2 * Math.PI * 4 * _time / LapSeconds) < -0.6;
        var lapMs = (int)(_time * 1000);
        var delta = (int)(180 * Math.Sin(_time / 7));
        var heat = running ? 1 : 0;
        return new TelemetryInfo
        {
            SpeedMps = Math.Round(_speed, 2),
            Gear = gear,
            Rpm = (int)(_car.MaxRpm * fraction),
            MaxRpm = _car.MaxRpm,
            RpmFraction = Math.Round(fraction, 3),
            ShiftUp = fraction > 0.93,
            ShiftDown = gear > 1 && fraction < 0.58 && braking,
            RpmLimiter = fraction > 0.985,
            Ignition = IsOn("is_ignition_on"),
            EngineRunning = running,
            StarterActive = _starter,
            AutoPitLimiter = false,
            TcActive = running && _values.GetValueOrDefault("tc_level") > 0 && gear <= 2 && !braking && _speed > 1,
            AbsActive = running && _values.GetValueOrDefault("abs_level") > 0 && braking,
            EscActive = false,
            DrsAvailable = _car.HasErs && _speed > 0.7 * _car.TopSpeedMps,
            ErsChargeFraction = _car.HasErs ? Math.Round(0.6 + 0.3 * Math.Cos(2 * Math.PI * _time / LapSeconds), 3) : null,
            InPitLane = false,
            InPitBox = false,
            WaterC = running ? 88 : 22,
            Fuel = new FuelInfo(
                Math.Round(_fuel, 2), _car.Tank, Math.Round(_fuel / _car.Tank, 4),
                _laps > 0 ? LitersPerLap : null, _laps > 0 ? Math.Round(_fuel / LitersPerLap, 2) : null),
            Lap = new LapInfo(
                lapMs, _lastLapMs, _bestLapMs, _bestLapMs + delta, _bestLapMs is null ? null : delta, true, _laps, _laps + 1, 15),
            Race = new RaceInfo(4, 18),
            Tyres =
            [
                Tyre(82, 183, 380, heat, braking), Tyre(84, 184, 395, heat, braking),
                Tyre(79, 179, 290, heat, braking), Tyre(80, 180, 300, heat, braking),
            ],
        };
    }

    private TyreInfo Tyre(double temperature, double pressure, double brake, int heat, bool braking) => new(
        Math.Round(22 + heat * (temperature - 22 + 4 * Math.Sin(_time / 5)), 1), Math.Round(pressure - 10 * (1 - heat), 1),
        Math.Round(22 + heat * (brake - 22 + (braking ? 120 : 0))), null, null, null);

    public void Dispose()
    {
    }
}
