namespace WorldsAdrift.Domain.World;

/// <summary>What a player wants with something that can be used in more than one way.</summary>
public enum Purpose
{
    /// <summary>What it is there for.</summary>
    Operate,

    /// <summary>To see what is in it.</summary>
    OpenContents,

    /// <summary>To make the engines stronger.</summary>
    Boost,
}
