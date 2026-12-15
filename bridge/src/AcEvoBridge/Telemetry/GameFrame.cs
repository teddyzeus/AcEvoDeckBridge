namespace AcEvoBridge.Telemetry;

internal enum GameStatus
{
    Closed,
    Unsupported,
    Menu,
    Replay,
    Paused,
    Spectator,
    Driving,
}

/// <summary>Un champ de réglage ou d'instrument, avec les bornes données par le jeu pour la voiture en cours.</summary>
internal sealed record Reading(double Value, double Min = 0, double Max = 0, bool Modifiable = false);

internal sealed record CarInfo(string Model, int MaxGears, bool HasErs);

internal sealed record FuelInfo(double Liters, double? CapacityLiters, double Fraction, double? LitersPerLap, double? LapsRemaining);

internal sealed record LapInfo(int? CurrentMs, int? LastMs, int? BestMs, int? PredictedMs, int? DeltaMs, bool Valid, int Count, int? Current, int? Total);

internal sealed record RaceInfo(int? Position, int? Cars);

internal sealed record TyreInfo(
    double TemperatureC, double PressureKpa, double BrakeTemperatureC,
    double? TemperatureNormalized, double? PressureNormalized, double? BrakeTemperatureNormalized);

/// <summary>Télémétrie telle que le protocole l'envoie : les noms des propriétés sont ceux du JSON (protocol/PROTOCOLE.md §2.2).</summary>
internal sealed record TelemetryInfo
{
    public required double SpeedMps { get; init; }
    public required int Gear { get; init; }
    public required int Rpm { get; init; }
    public required int? MaxRpm { get; init; }
    public required double RpmFraction { get; init; }
    public required bool ShiftUp { get; init; }
    public required bool ShiftDown { get; init; }
    public required bool RpmLimiter { get; init; }
    public required bool Ignition { get; init; }
    public required bool EngineRunning { get; init; }
    public required bool StarterActive { get; init; }
    public required bool AutoPitLimiter { get; init; }
    public required bool TcActive { get; init; }
    public required bool AbsActive { get; init; }
    public required bool EscActive { get; init; }
    public required bool DrsAvailable { get; init; }
    public required double? ErsChargeFraction { get; init; }
    public required bool InPitLane { get; init; }
    public required bool InPitBox { get; init; }
    public required double WaterC { get; init; }
    public required FuelInfo Fuel { get; init; }
    public required LapInfo Lap { get; init; }
    public required RaceInfo Race { get; init; }

    /// <summary>Avant gauche, avant droit, arrière gauche, arrière droit.</summary>
    public required TyreInfo[] Tyres { get; init; }
}

/// <summary>Une image du jeu, indépendante de sa source.</summary>
internal sealed record GameFrame
{
    public static readonly GameFrame Closed = new() { Status = GameStatus.Closed };

    public required GameStatus Status { get; init; }
    public string? GameVersion { get; init; }
    public string? SharedMemoryVersion { get; init; }

    /// <summary>null : inconnu, traité comme « en ligne ».</summary>
    public bool? Online { get; init; }
    public string? Track { get; init; }
    public CarInfo? Car { get; init; }
    public TelemetryInfo? Telemetry { get; init; }

    /// <summary>Champs nommés comme dans SharedFileOut.h ; vide sans voiture.</summary>
    public IReadOnlyDictionary<string, Reading> Readings { get; init; } = new Dictionary<string, Reading>();
    public string? PerformanceModeName { get; init; }
}

internal interface ITelemetrySource : IDisposable
{
    GameFrame Read();
}
