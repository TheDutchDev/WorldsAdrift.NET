using System.Numerics;

namespace WorldsAdrift.Domain.World.Islands;

/// <summary>
/// Where things stood on the island for new players, seen from that island. This was only known to the original server. It was
/// worked out from the shape of the ground and from the places where the game explains something.
/// </summary>
public static class Haven
{
    /// <summary>The wreck in which new players wake up. Its dome closes the hole in the deck of the ship on the island, and its hatch opens onto that deck.</summary>
    public static Spot Wreck { get; } =
        new(new WorldPosition(206, 17, -2.5f), Quaternion.CreateFromAxisAngle(Vector3.UnitY, float.DegreesToRadians(185)));

    /// <summary>The revival chamber that takes them to the rest of the world. Its door faces the mountain.</summary>
    public static Spot Teleporter { get; } = new(new WorldPosition(0, 54.8, 0), Quaternion.CreateFromAxisAngle(Vector3.UnitY, 0.64f));
}
