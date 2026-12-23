namespace WorldsAdrift.Domain.World.Creatures;

/// <summary>Whom a creature is angry with, and for how long. How long is a guess.</summary>
public sealed class Temper
{
    private static readonly TimeSpan Memory = TimeSpan.FromSeconds(30);

    private TimeSpan _remaining;

    public PlayerEntity? Offender { get; private set; }

    public bool IsAngry => Offender is not null;

    public void Provoke(PlayerEntity offender)
    {
        Offender = offender;
        _remaining = Memory;
    }

    public void Cool(TimeSpan elapsed)
    {
        _remaining -= elapsed;
        if (_remaining <= TimeSpan.Zero)
        {
            Forgive();
        }
    }

    public void Forgive() => Offender = null;
}
