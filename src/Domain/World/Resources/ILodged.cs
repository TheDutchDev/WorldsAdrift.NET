using WorldsAdrift.Domain.World.Physics;

namespace WorldsAdrift.Domain.World.Resources;

/// <summary>Something that is stuck to something else until it comes loose and falls.</summary>
public interface ILodged : IPhysicalBody
{
    WorldEntity Support { get; }

    bool IsLodged { get; }
}
