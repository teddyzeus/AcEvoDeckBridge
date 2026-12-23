namespace AcEvoBridge.Controls;

/// <summary>
/// Assistant d'assignation : seule exception à « rien n'est envoyé hors conduite ». Jamais actif au démarrage ;
/// s'arrête après 5 minutes, au départ du client qui l'a activé, ou sur demande.
/// </summary>
internal sealed class AssignMode(Action<string> log, Func<long>? clock = null)
{
    public const int DurationMs = 5 * 60 * 1000;

    private readonly object _sync = new();
    private readonly Func<long> _clock = clock ?? (() => Environment.TickCount64);
    private long? _owner;
    private long _end;

    /// <summary>Secondes restantes, ou null si l'assistant est arrêté.</summary>
    public int? RemainingS
    {
        get
        {
            lock (_sync)
            {
                if (_owner is null)
                {
                    return null;
                }

                var left = _end - _clock();
                if (left > 0)
                {
                    return (int)((left + 999) / 1000);
                }

                End(ConsoleText.Current.AssignTimeUp);
                return null;
            }
        }
    }

    public bool IsActive => RemainingS is not null;

    public void Start(long client)
    {
        lock (_sync)
        {
            _owner = client;
            _end = _clock() + DurationMs;
            log(ConsoleText.Current.AssignStarted);
        }
    }

    public void Stop(string why)
    {
        lock (_sync)
        {
            if (_owner is not null)
            {
                End(why);
            }
        }
    }

    public void ClientGone(long client)
    {
        lock (_sync)
        {
            if (_owner == client)
            {
                End(ConsoleText.Current.ClientGone);
            }
        }
    }

    private void End(string why)
    {
        _owner = null;
        log(ConsoleText.Current.AssignStopped(why));
    }
}
