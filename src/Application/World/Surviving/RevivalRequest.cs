namespace WorldsAdrift.Application.World.Surviving;

public enum RevivalRequest
{
    /// <summary>The player wants to come back as near as possible.</summary>
    ReviveNearby,

    /// <summary>The player wants to come back on another island.</summary>
    ReviveElsewhere,

    /// <summary>The player wants to come back at the personal reviver.</summary>
    ReviveAboard,

    /// <summary>The client wants to know how the personal reviver is.</summary>
    AskForReviver,

    /// <summary>The ground at that place is there.</summary>
    Arrive,
}
