using WorldsAdrift.Domain.World.Islands;

namespace WorldsAdrift.Domain.World.Resources;

/// <summary>Something that comes back some time after it was used up.</summary>
public interface IRegrowing
{
    Spot Spot { get; }

    /// <summary>What it consists of.</summary>
    Material Material { get; }

    /// <summary>What stays behind until then.</summary>
    WorldEntity Remains { get; }
}
