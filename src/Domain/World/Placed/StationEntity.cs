using WorldsAdrift.Domain.Crafting;

namespace WorldsAdrift.Domain.World.Placed;

/// <summary>A place to craft that a player put down.</summary>
public abstract class StationEntity(EntityId id, PlacedItem origin, CraftingPlace kind) : PlacedEntity(id, origin), IStation
{
    private readonly WorkSpot _spot = new(kind);

    public Workbench? Workbench => _spot.Workbench;

    public PlayerEntity? Crafter => _spot.Crafter;

    protected override bool IsInUse => base.IsInUse || _spot.HasMaterials;

    public override bool IsFreeFor(PlayerEntity player) => base.IsFreeFor(player) && _spot.IsFreeFor(player);

    public Workbench Open(PlayerEntity crafter) => _spot.Open(crafter);
}
