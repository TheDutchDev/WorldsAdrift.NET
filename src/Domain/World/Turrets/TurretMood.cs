namespace WorldsAdrift.Domain.World.Turrets;

/// <summary>What a turret is doing.</summary>
public enum TurretMood
{
    /// <summary>It is folded and waits for somebody.</summary>
    Asleep,

    /// <summary>It unfolds.</summary>
    Waking,

    /// <summary>It sees somebody.</summary>
    Attacking,

    /// <summary>It shoots at where it saw somebody last.</summary>
    Guessing,

    /// <summary>It gave up but is still ready.</summary>
    Alert,

    Broken,
}
