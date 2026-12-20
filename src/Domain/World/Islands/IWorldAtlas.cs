namespace WorldsAdrift.Domain.World.Islands;

/// <summary>The map of the world.</summary>
public interface IWorldAtlas
{
    /// <summary>The length of its sides, in metres. Its middle is the origin.</summary>
    int EdgeLength { get; }

    IReadOnlyList<Region> Regions { get; }

    IReadOnlyList<Island> Islands { get; }
}
