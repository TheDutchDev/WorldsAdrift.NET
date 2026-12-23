namespace WorldsAdrift.Domain.World.Weather;

/// <summary>The lightning that strikes an island from below. It is short, and stays away for long.</summary>
/// <param name="untilStart">The time until the first one.</param>
public sealed class Understorm(TimeSpan untilStart)
{
    /// <summary>Players of the original game wrote that it takes less than a minute.</summary>
    public static readonly TimeSpan Duration = TimeSpan.FromSeconds(45);

    public TimeSpan UntilStart { get; private set; } = untilStart;

    /// <summary>Zero while there is none.</summary>
    public TimeSpan UntilEnd { get; private set; }

    public bool IsRaging => UntilEnd > TimeSpan.Zero;

    /// <summary>Lets time pass. Returns whether it has just ended.</summary>
    /// <param name="elapsed">The time since the last time.</param>
    /// <param name="calm">The time until the next one, when it ends now.</param>
    public bool Advance(TimeSpan elapsed, TimeSpan calm)
    {
        if (!IsRaging)
        {
            UntilStart = Later(UntilStart - elapsed);
            UntilEnd = UntilStart == TimeSpan.Zero ? Duration : TimeSpan.Zero;
            return false;
        }

        UntilEnd = Later(UntilEnd - elapsed);
        UntilStart = IsRaging ? TimeSpan.Zero : calm;
        return !IsRaging;
    }

    private static TimeSpan Later(TimeSpan time) => time > TimeSpan.Zero ? time : TimeSpan.Zero;
}
