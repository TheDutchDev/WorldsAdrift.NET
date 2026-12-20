using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.Crafting;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.Ships;
using WorldsAdrift.Domain.World.Resources;
using WorldsAdrift.Domain.World.Ships;

namespace WorldsAdrift.Domain.World;

public sealed class PlayerEntity(EntityId id, Character character, WorldPosition position, Inventory inventory, Knowledge knowledge, HullDesigns hullDesigns)
    : WorldEntity(id, new Prefab(PrefabName), position), IWorkplace
{
    private const string PrefabName = "Traveller";
    private static readonly Prefab OwnPrefab = new(PrefabName, "Player");

    public Character Character { get; } = character;

    public Inventory Inventory { get; } = inventory;

    public Knowledge Knowledge { get; } = knowledge;

    public HullDesigns HullDesigns { get; } = hullDesigns;

    public Health Health { get; } = new();

    /// <summary>Whether the player is done with the island for new players.</summary>
    public bool HasLeftHaven { get; set; }

    /// <summary>
    /// Whether the server took the player somewhere, but the client is not there yet. Until then, it still tells where the
    /// player was before.
    /// </summary>
    public bool IsTravelling { get; private set; }

    /// <summary>How often the server has taken the player somewhere.</summary>
    public int Journeys { get; private set; }

    public Whereabouts Whereabouts => new(Position, HasLeftHaven);

    public override float ViewDistance => 1500;

    /// <summary>The crafting function of the gauntlet.</summary>
    public Workbench Workbench { get; } = new(inventory);

    /// <summary>Where the player crafts: at the station in use, or with the gauntlet.</summary>
    public EntityId CraftingPlace { get; set; } = id;

    /// <summary>What nobody else can use until the player is done with it.</summary>
    public WorldEntity? Using { get; set; }

    /// <summary>The item for which the player is choosing a place.</summary>
    public int? PlacingItemId { get; set; }

    /// <summary>The ship part that the player is moving.</summary>
    public ShipPartEntity? Lifting { get; set; }

    public int SelectedHotBarSlot { get; set; }

    /// <summary>How often the firearm in the player's hand can shoot, or null when there is none.</summary>
    public int? Ammunition { get; set; }

    /// <summary>Which part of which tree the salvage tool points at.</summary>
    public TreeAim TreeAim { get; set; } = TreeAim.None;

    public HeldItemEntity? Held { get; set; }

    /// <summary>The item in the selected hot bar slot. The gauntlet's own tools are not items.</summary>
    public Item? SelectedItem => Inventory.OnHotBar(SelectedHotBarSlot);

    public override Prefab PrefabSeenBy(PlayerEntity viewer) => viewer == this ? OwnPrefab : Prefab;

    public override bool IsControlledBy(PlayerEntity player) => player == this;

    public void BeginJourney()
    {
        Journeys++;
        IsTravelling = true;
    }

    public void EndJourney() => IsTravelling = false;
}
