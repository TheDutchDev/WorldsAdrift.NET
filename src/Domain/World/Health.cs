namespace WorldsAdrift.Domain.World;

/// <summary>How well a player is. The number of points is the game's; how fast they come back is a guess.</summary>
public sealed class Health
{
    public const int Full = 200;

    private const double PointsPerSecond = 2;
    private static readonly TimeSpan TimeToRest = TimeSpan.FromSeconds(10);

    private double _points = Full;
    private TimeSpan _rested;

    /// <summary>Rounded up, so that only the dead have none.</summary>
    public int Points => (int)Math.Ceiling(_points);

    public bool IsAlive => _points > 0;

    public int Deaths { get; private set; }

    public void Harm(int damage)
    {
        if (!IsAlive || damage <= 0)
        {
            return;
        }

        _points = Math.Max(0, _points - damage);
        _rested = TimeSpan.Zero;
        if (!IsAlive)
        {
            Deaths++;
        }
    }

    /// <summary>Wounds heal by themselves after a while.</summary>
    public void Recover(TimeSpan elapsed)
    {
        if (!IsAlive)
        {
            return;
        }

        _rested += elapsed;
        if (_rested > TimeToRest)
        {
            _points = Math.Min(Full, _points + (PointsPerSecond * elapsed.TotalSeconds));
        }
    }

    /// <summary>Food and bandages help at once.</summary>
    public void Gain(int points)
    {
        if (IsAlive)
        {
            _points = Math.Min(Full, _points + points);
        }
    }

    public void Restore() => _points = Full;
}
