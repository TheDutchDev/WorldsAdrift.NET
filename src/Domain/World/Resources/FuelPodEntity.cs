using WorldsAdrift.Domain.World.Physics;
using System.Numerics;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.World.Islands;

namespace WorldsAdrift.Domain.World.Resources;

/// <summary>
/// A canister of fuel, which the game's files call an egg. The first hit knocks it out of its cradle.
/// </summary>
public sealed class FuelPodEntity(EntityId id, FuelCradleEntity cradle, Material fuel, BodyModel body)
    : ResourceEntity(id, new Prefab("Egg"), PositionIn(cradle), cradle.Rotation, fuel), ISalvageable, ILodged, IRegrowing
{
    private const float HeightInCradle = 0.71f;

    /// <summary>Four times what the wiki tells, because the last large update raised it.</summary>
    private readonly Queue<int> _yields = new([32, 32, 36]);

    public Spot Spot => cradle.Spot;

    public WorldEntity Support => cradle;

    public override WorldEntity Anchor => cradle;

    public WorldEntity Remains => cradle;

    public bool IsLodged { get; private set; } = true;

    public BodyModel Body { get; } = body;

    public ItemStack? Yield => _yields.TryPeek(out int amount) ? Material.Amount(amount) : null;

    public bool Salvage()
    {
        _yields.Dequeue();
        IsLodged = false;
        return _yields.Count > 0;
    }

    private static WorldPosition PositionIn(FuelCradleEntity cradle) =>
        cradle.Position + Vector3.Transform(new Vector3(0, HeightInCradle, 0), cradle.Rotation);
}
