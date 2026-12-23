namespace WorldsAdrift.Domain.World.Ships;

/// <summary>Something special that a ship can do for a short while, and not too often.</summary>
/// <param name="duration">How long it lasts.</param>
/// <param name="pause">How long it takes after that before it can start again.</param>
public sealed class ShipEffect(TimeSpan duration, TimeSpan pause)
{
    private DateTimeOffset _readyAt = DateTimeOffset.MinValue;

    public TimeSpan Duration => duration;

    public bool IsActive { get; private set; }

    /// <summary>Returns false when it is too early for another one.</summary>
    public bool Begin(DateTimeOffset now)
    {
        if (now < _readyAt)
        {
            return false;
        }

        IsActive = true;
        _readyAt = now + duration + pause;
        return true;
    }

    public void End() => IsActive = false;
}
