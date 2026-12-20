namespace WorldsAdrift.Domain.World;

/// <summary>The components through which the physics program tells what happened.</summary>
public static class PhysicsComponents
{
    /// <summary>TreeFSimState: the sections of a tree, and the parts that came off.</summary>
    public static ComponentId Tree { get; } = new(1036);
}
