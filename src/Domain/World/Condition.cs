namespace WorldsAdrift.Domain.World;

/// <summary>How much damage something has, and how much it can still take.</summary>
/// <param name="most">What it can take when it is new.</param>
/// <param name="damage">What it has already taken. It never begins destroyed.</param>
public sealed class Condition(int most, int damage = 0)
{
    /// <summary>Below this share, it no longer works. The client uses the same for parts of ships.</summary>
    public float LeastToWork { get; init; } = 0.2f;

    /// <summary>How many times as much damage it takes.</summary>
    public int Weakness { get; set; } = 1;

    /// <summary>How many times as much a repair does.</summary>
    public int Recovery { get; set; } = 1;

    public int Most { get; } = most;

    public int Left { get; private set; } = Math.Clamp(most - damage, 1, most);

    public int Damage => Most - Left;

    /// <summary>From 0 to 1.</summary>
    public float Share => (float)Left / Most;

    public bool IsWorking => Share >= LeastToWork;

    public bool IsDestroyed => Left == 0;

    public void Worsen(int damage) => Left = Math.Max(0, Left - (Math.Max(0, damage) * Weakness));

    public void Mend(int repair) => Left = Math.Min(Most, Left + (Math.Max(0, repair) * Recovery));
}
