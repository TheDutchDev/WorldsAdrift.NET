namespace WorldsAdrift.Domain.World;

/// <summary>An invisible entity that tells about the world as a whole, such as the climate of each region.</summary>
public sealed class GlobalEntity(EntityId id) : WorldEntity(id, new Prefab("GlobalEntity"), WorldPosition.Origin)
{
    public override float ViewDistance => float.PositiveInfinity;
}
