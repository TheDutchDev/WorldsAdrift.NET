using System.Numerics;
using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.Crafting;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.Ships;
using WorldsAdrift.Domain.Social;
using WorldsAdrift.Domain.World.Resources;
using WorldsAdrift.Domain.World.Ships;

namespace WorldsAdrift.Domain.World;

public sealed class PlayerEntity(EntityId id, Character character, WorldPosition position, Inventory inventory, Knowledge knowledge, HullDesigns hullDesigns)
    : WorldEntity(id, new Prefab(PrefabName), position), IWorkplace
{
    private const int RepairToolSlot = 1;

    private const string PrefabName = "Traveller";
    private static readonly Prefab OwnPrefab = new(PrefabName, "Player");

    public Character Character { get; } = character;

    public Inventory Inventory { get; } = inventory;

    public Knowledge Knowledge { get; } = knowledge;

    public HullDesigns HullDesigns { get; } = hullDesigns;

    public Health Health { get; } = new();

    /// <summary>Whether the client is done loading. It loads again when the player is taken somewhere else.</summary>
    public bool IsActive { get; set; }

    public QuestLog Quests { get; set; } = QuestLog.Empty;

    /// <summary>What the client remembers about the player, by name.</summary>
    public IReadOnlyDictionary<string, string> Notes { get; set; } = new Dictionary<string, string>();

    /// <summary>The player's crew and alliance.</summary>
    public Affiliation Affiliation { get; set; } = Affiliation.None;

    /// <summary>When the player last used the beacon that leads to the crew.</summary>
    public DateTimeOffset? LastBeacon { get; set; }

    /// <summary>Whether the player is done with the island for new players.</summary>
    public bool HasLeftHaven { get; set; }

    /// <summary>
    /// Whether the server took the player somewhere, but the client is not there yet. Until then, it still tells where the
    /// player was before.
    /// </summary>
    public bool IsTravelling { get; private set; }

    /// <summary>How often the server has taken the player somewhere.</summary>
    public int Journeys { get; private set; }

    /// <summary>Null when the player is free to walk around.</summary>
    public Footing? Footing { get; private set; }

    public override WorldPosition Position => Footing is { } footing
        ? footing.Ship.Position + Vector3.Transform(footing.Place.Position, footing.Ship.Rotation)
        : base.Position;

    public override Quaternion Rotation => Footing is { } footing ? footing.Ship.Rotation * footing.Place.Rotation : base.Rotation;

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

    /// <summary>The first slots of the hot bar always hold the same tools.</summary>
    public bool HasRepairToolInHand => SelectedHotBarSlot == RepairToolSlot;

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
        CountJourney();
        IsTravelling = true;
        IsActive = false;
    }

    /// <summary>Every request that moves the player has its own number.</summary>
    public void CountJourney() => Journeys++;

    public void EndJourney()
    {
        IsTravelling = false;
        IsActive = true;
    }

    /// <summary>Puts the player somewhere on a ship, which carries the player along.</summary>
    public void Board(ShipEntity ship, LocalPlace place) => Footing = new Footing(ship, place);

    public void HoldOnto(ShipEntity ship)
    {
        Quaternion toShip = Quaternion.Inverse(ship.Rotation);
        Board(ship, new LocalPlace(Vector3.Transform(Position - ship.Position, toShip), toShip * Rotation));
    }

    public void LetGo()
    {
        (WorldPosition position, Quaternion rotation) = (Position, Rotation);
        Footing = null;
        MoveTo(position, rotation, TimeSpan.Zero);
    }
}
