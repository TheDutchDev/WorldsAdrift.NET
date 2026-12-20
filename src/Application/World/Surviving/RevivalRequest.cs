namespace WorldsAdrift.Application.World.Surviving;

public enum RevivalRequest
{
    /// <summary>The player wants to come back as near as possible.</summary>
    ReviveNearby,

    /// <summary>The player wants to come back on another island.</summary>
    ReviveElsewhere,

    /// <summary>The ground at that place is there.</summary>
    Arrive,
}
