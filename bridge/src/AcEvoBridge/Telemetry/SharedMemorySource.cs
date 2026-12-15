using System.Diagnostics;

namespace AcEvoBridge.Telemetry;

/// <summary>Lit la mémoire partagée officielle d'ACE. N'est utilisée que depuis la boucle de lecture.</summary>
internal sealed class SharedMemorySource(bool detectSpectator, Action<string> log) : ITelemetrySource
{
    public const string GameProcess = "AssettoCorsaEVO";

    private const int ProcessCheckMs = 1000;
    private const int FrozenMs = 2000;

    /// <summary>Versions de la mémoire partagée dont la disposition est connue.</summary>
    private static readonly string[] KnownVersions = ["1.0"];

    private SharedBlock<SPageFilePhysics>? _physics;
    private SharedBlock<SPageFileGraphicEvo>? _graphics;
    private SharedBlock<SPageFileStaticEvo>? _static;
    private long _nextProcessCheck;
    private bool _gameRunning;
    private byte[] _lastPhysics = [];
    private byte[] _lastGraphics = [];
    private long _lastChange;
    private bool _idsDiffered;

    public GameFrame Read()
    {
        var now = Environment.TickCount64;
        if (now >= _nextProcessCheck)
        {
            _nextProcessCheck = now + ProcessCheckMs;
            _gameRunning = IsGameRunning();
        }

        if (!_gameRunning)
        {
            // Garder un bloc ouvert le ferait survivre au jeu.
            Close();
            return GameFrame.Closed;
        }

        _physics ??= SharedBlock<SPageFilePhysics>.TryOpen("acevo_pmf_physics");
        _graphics ??= SharedBlock<SPageFileGraphicEvo>.TryOpen("acevo_pmf_graphics");
        _static ??= SharedBlock<SPageFileStaticEvo>.TryOpen("acevo_pmf_static");
        if (_physics is null || _graphics is null || _static is null)
        {
            return GameFrame.Closed;
        }

        if (!_static.IsLargeEnough)
        {
            return new GameFrame { Status = GameStatus.Unsupported };
        }

        var statics = _static.Read(hasPacketId: false);
        var version = FrameMapper.SharedMemoryVersion(statics);
        var known = new GameFrame { Status = GameStatus.Menu, GameVersion = FrameMapper.GameVersion(statics), SharedMemoryVersion = version };
        if (version is null)
        {
            return known; // Le jeu n'a pas encore rempli le bloc.
        }

        if (!KnownVersions.Contains(version) || !_physics.IsLargeEnough || !_graphics.IsLargeEnough)
        {
            return known with { Status = GameStatus.Unsupported };
        }

        var physics = _physics.Read();
        var graphics = _graphics.Read();
        return FrameMapper.Map(physics, graphics, statics, Status(graphics, now));
    }

    private GameStatus Status(in SPageFileGraphicEvo g, long now)
    {
        if (!_physics!.Bytes.SequenceEqual(_lastPhysics) || !_graphics!.Bytes.SequenceEqual(_lastGraphics))
        {
            _lastPhysics = _physics.Bytes.ToArray();
            _lastGraphics = _graphics!.Bytes.ToArray();
            _lastChange = now;
        }

        // Comparaison à vérifier en jeu : par défaut, elle est seulement notée au journal.
        var differs = FrameMapper.IsOtherCar(g);
        if (differs != _idsDiffered)
        {
            _idsDiffered = differs;
            log(differs
                ? $"La voiture suivie par la caméra n'est pas celle du joueur{(detectSpectator ? "" : " (detectSpectator est à false : ignoré)")}."
                : "La voiture suivie par la caméra est celle du joueur.");
        }

        return FrameMapper.MapStatus(g.status) switch
        {
            GameStatus.Driving when detectSpectator && differs => GameStatus.Spectator,
            GameStatus.Driving when now - _lastChange > FrozenMs => GameStatus.Paused,
            var status => status,
        };
    }

    private static bool IsGameRunning()
    {
        var processes = Process.GetProcessesByName(GameProcess);
        foreach (var process in processes)
        {
            process.Dispose();
        }

        return processes.Length > 0;
    }

    private void Close()
    {
        _physics?.Dispose();
        _graphics?.Dispose();
        _static?.Dispose();
        _physics = null;
        _graphics = null;
        _static = null;
    }

    public void Dispose() => Close();
}
