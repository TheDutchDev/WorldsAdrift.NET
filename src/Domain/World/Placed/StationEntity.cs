using WorldsAdrift.Domain.Crafting;

namespace WorldsAdrift.Domain.World.Placed;

/// <summary>A place to craft. The materials on it belong to the player who brought them, until they are used or returned.</summary>
public abstract class StationEntity(EntityId id, PlacedItem origin, CraftingPlace kind) : PlacedEntity(id, origin), IWorkplace
{
    public Workbench? Workbench { get; private set; }

    public PlayerEntity? Crafter { get; private set; }

    private bool HasMaterials => Workbench is { IsEmpty: false };

    protected override bool IsInUse => base.IsInUse || HasMaterials;

    public override bool IsFreeFor(PlayerEntity player) => base.IsFreeFor(player) && (!HasMaterials || Crafter == player);

    /// <summary>The schematic of the previous player stays on the station.</summary>
    public Workbench Open(PlayerEntity crafter)
    {
        if (Workbench is null || Crafter != crafter)
        {
            Schematic? previous = Workbench?.Schematic;
            Workbench = new Workbench(crafter.Inventory, kind);
            Workbench.Select(previous);
            Crafter = crafter;
        }

        return Workbench;
    }
}
