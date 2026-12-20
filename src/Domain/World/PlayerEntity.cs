using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.Crafting;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.World.Resources;

namespace WorldsAdrift.Domain.World;

public sealed class PlayerEntity(EntityId id, Character character, WorldPosition position, Inventory inventory)
    : WorldEntity(id, new Prefab(PrefabName), position)
{
    private const string PrefabName = "Traveller";
    private static readonly Prefab OwnPrefab = new(PrefabName, "Player");

    public Character Character { get; } = character;

    public Inventory Inventory { get; } = inventory;

    /// <summary>The crafting function of the gauntlet.</summary>
    public Workbench Workbench { get; } = new(inventory);

    public int SelectedHotBarSlot { get; set; }

    /// <summary>Which part of which tree the salvage tool points at.</summary>
    public TreeAim TreeAim { get; set; } = TreeAim.None;

    public HeldItemEntity? Held { get; set; }

    /// <summary>The item in the selected hot bar slot. The gauntlet's own tools are not items.</summary>
    public Item? SelectedItem => Inventory.OnHotBar(SelectedHotBarSlot);

    public override Prefab PrefabSeenBy(PlayerEntity viewer) => viewer == this ? OwnPrefab : Prefab;

    public override bool IsControlledBy(PlayerEntity player) => player == this;
}
