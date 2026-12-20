using WorldsAdrift.Domain.Items;

namespace WorldsAdrift.Domain.World.Placed;

public sealed class StorageEntity(EntityId id, PlacedItem origin) : PlacedEntity(id, origin), IContainer
{
    private static readonly InventoryGrid Grid = new(Width: 10, Height: 6);

    public Inventory Contents { get; } = new(Grid, origin.Contents);

    protected override bool IsInUse => base.IsInUse || !Contents.IsEmpty;

    public override PlacedItem ToPlacedItem() => base.ToPlacedItem() with { Contents = [.. Contents.Items] };
}
