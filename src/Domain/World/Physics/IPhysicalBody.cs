namespace WorldsAdrift.Domain.World.Physics;

/// <summary>Something that other things bump into, or that can fall itself.</summary>
public interface IPhysicalBody
{
    BodyModel Body { get; }
}
