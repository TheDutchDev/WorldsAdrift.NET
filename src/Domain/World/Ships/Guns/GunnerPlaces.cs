using System.Numerics;
using WorldsAdrift.Domain.Crafting;

namespace WorldsAdrift.Domain.World.Ships.Guns;

/// <summary>Where the gunner stands, seen from the gun. Every mount in the game's files has a mark for it.</summary>
internal static class GunnerPlaces
{
    private const string Mount = "Mount";

    /// <summary>The gunner of a swivel gun stands beside it, with the gun on the left.</summary>
    private static readonly Quaternion Sideways = Quaternion.CreateFromAxisAngle(Vector3.UnitY, float.DegreesToRadians(65));

    private static readonly Dictionary<string, LocalPlace> Known = new()
    {
        ["Cannon_Mount_001"] = Behind(0.19f, 0.94f),
        ["Cannon_Mount_002"] = Behind(0.17f, 1.49f),
        ["Cannon_Mount_003"] = Behind(0.13f, 1.11f),
        ["Cannon_Mount_004"] = Behind(0.07f, 1.48f),
        ["Cannon_Mount_005"] = Behind(0.16f, 1.18f),
        ["Cannon_Mount_006"] = Behind(0.32f, 1.62f),
        ["Cannon_Mount_007"] = Behind(0.32f, 1.62f),
        ["Cannon_Mount_008"] = Behind(0.28f, 1.62f),
        ["Swivel_Gun_Mount_001"] = Beside(0.19f),
        ["Swivel_Gun_Mount_002"] = Beside(0.19f),
        ["Swivel_Gun_Mount_003"] = Beside(0.19f),
        ["Swivel_Gun_Mount_004"] = Beside(0.25f),
        ["Swivel_Gun_Mount_005"] = Beside(0.19f),
    };

    /// <summary>Returns null for a gun without a mount that is known.</summary>
    public static LocalPlace? For(Design? design) =>
        design is not null && design.Modules.TryGetValue(Mount, out string? mount) ? Known.GetValueOrDefault(mount) : null;

    private static LocalPlace Behind(float height, float distance) => new(new Vector3(0, height, -distance), Quaternion.Identity);

    private static LocalPlace Beside(float height) => new(new Vector3(-0.37f, height, -0.21f), Sideways);
}
