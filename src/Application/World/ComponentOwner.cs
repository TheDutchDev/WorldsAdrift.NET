namespace WorldsAdrift.Application.World;

/// <summary>Who decides about a component. Everyone else only gets to see it.</summary>
public enum ComponentOwner
{
    Server,

    /// <summary>The client of the player who controls the entity.</summary>
    Client,

    /// <summary>The program that calculates how things move and collide.</summary>
    Physics,
}
