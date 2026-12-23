using System.Numerics;
using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.Crafting;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.Ships;
using WorldsAdrift.Domain.World.Placed;

namespace WorldsAdrift.Domain.World.Ships;

/// <summary>Here players draw hulls, build them, and attach parts to the ship that is docked.</summary>
public sealed class ShipyardEntity(EntityId id, PlacedItem origin) : StationEntity(id, origin, CraftingPlace.Shipyard)
{
    /// <summary>Within this distance in metres, parts can be moved and ships can dock.</summary>
    public const float Range = 35;

    /// <summary>A guess.</summary>
    private const int Toughness = 1_000;

    private const float HeightOfShip = 3;

    private readonly HashSet<CharacterUid> _members = [.. origin.Members];
    private readonly List<ItemStack> _leftovers = [.. origin.Contents.Select(item => item.Stack)];
    private PlayerEntity? _lastEditor;

    /// <summary>Those who may use it.</summary>
    public IReadOnlyCollection<CharacterUid> Members => _members;

    public override Condition Condition { get; } = new(Toughness, origin.Damage);

    public ShipEntity? DockedShip { get; private set; }

    public HullDraft? Draft { get; private set; }

    /// <summary>The blueprint of a whole ship that is being built.</summary>
    public BlueprintOrder? Order { get; private set; }

    /// <summary>Who is changing the draft.</summary>
    public PlayerEntity? Editor { get; private set; }

    protected override bool IsInUse => base.IsInUse || DockedShip is not null || Materials.Any();

    /// <summary>What players brought for blueprints.</summary>
    private IEnumerable<ItemStack> Materials => _leftovers.Concat(Order?.Materials ?? []);

    public override PlacedItem ToPlacedItem() => base.ToPlacedItem() with
    {
        Members = [.. _members],
        Damage = Condition.Damage,
        Contents = [.. Materials.Select(material => new Item(Id: 0, material, Position: null))],
    };

    public bool Admit(PlayerEntity player) => _members.Add(player.Character.Uid);

    public bool IsMember(PlayerEntity player) => _members.Contains(player.Character.Uid);

    public bool Reaches(WorldPosition position) => (position - Position).Length() <= Range;

    /// <summary>Where a ship with this hull hangs while it is docked.</summary>
    public WorldPosition BerthOf(Hull hull) => BerthOf(hull, Rotation);

    /// <param name="hull">The hull of the ship.</param>
    /// <param name="heading">A ship keeps its heading when it docks.</param>
    public WorldPosition BerthOf(Hull hull, Quaternion heading)
    {
        Vector3 middle = (hull.Lowest + hull.Highest) / 2;
        Vector3 bottom = new(middle.X, hull.Lowest.Y, middle.Z);
        return Position + (new Vector3(0, HeightOfShip, 0) - Vector3.Transform(bottom, heading));
    }

    public bool DockShip(ShipEntity ship)
    {
        if (DockedShip is not null)
        {
            return false;
        }

        DockedShip = ship;
        ship.Dock = this;
        Forget();
        _leftovers.AddRange(Order?.Materials ?? []);
        Order = null;
        Workbench?.Select(null);
        return true;
    }

    /// <summary>Does what is needed when the player leaves the world.</summary>
    public void Dismiss(PlayerEntity player)
    {
        if (Draft?.Owner == player || Editor == player)
        {
            Forget();
        }
    }

    public void ReleaseShip()
    {
        if (DockedShip is { } ship)
        {
            ship.Dock = null;
            DockedShip = null;
        }
    }

    /// <summary>
    /// Shows a design of the player who uses the shipyard, and prepares to build it. A drawing of it that is not saved yet stays,
    /// because the client also asks for this when the player is done drawing.
    /// </summary>
    public bool Load(PlayerEntity player, int slot) =>
        (User == player && Draft is { IsModified: true } draft && draft.Owner == player && draft.Slot == slot) || Reset(player, slot);

    /// <summary>Shows the saved design, without what the player drew since.</summary>
    public bool Reset(PlayerEntity player, int slot)
    {
        if (User != player || DockedShip is not null || Order?.Materials.Any() == true
            || player.HullDesigns.InSlot(slot) is not { } design || !Open(player).Select(FrameRecipe.For(design)))
        {
            return false;
        }

        Order = null;
        Draft = new HullDraft(player, slot, design.Hull, IsModified: false);
        return true;
    }

    /// <summary>Gives the design that is about to be built its new name. Returns whether it was that design.</summary>
    public bool Relabel(PlayerEntity player, int slot) =>
        Draft is { } draft && draft.Owner == player && draft.Slot == slot
        && player.HullDesigns.InSlot(slot) is { } design && Workbench?.Revise(FrameRecipe.For(design)) == true;

    /// <summary>Prepares to build a whole ship, or with null no longer does so. Its materials have to be gone first.</summary>
    public bool Load(PlayerEntity player, BlueprintOrder? order)
    {
        if (User != player || Order?.Materials.Any() == true || (order is not null && (DockedShip is not null || !Unload(player))))
        {
            return false;
        }

        Order = order;
        return true;
    }

    /// <summary>Gives back materials without a blueprint. Returns whether there were any.</summary>
    public bool ReturnLeftovers(Inventory inventory) => _leftovers.RemoveAll(stack => inventory.Add(stack)) > 0;

    public bool Unload(PlayerEntity player)
    {
        if (User != player || Workbench?.Select(null) == false)
        {
            return false;
        }

        Draft = null;
        return true;
    }

    /// <summary>Stores the draft as one of the owner's designs.</summary>
    public bool Save(PlayerEntity player, int slot) =>
        User == player && Draft is { } draft && draft.Owner == player && player.HullDesigns.Redraw(slot, draft.Hull) && Reset(player, slot);

    public bool BeginEditing(PlayerEntity player)
    {
        if (User != player || Draft is null)
        {
            return false;
        }

        _lastEditor = Editor = player;
        return true;
    }

    public bool StopEditing(PlayerEntity player)
    {
        bool wasEditing = Editor == player;
        Editor = wasEditing ? null : Editor;
        return wasEditing;
    }

    /// <summary>The last change still comes in after the player has stopped editing.</summary>
    public bool Redraw(PlayerEntity player, Hull hull)
    {
        if (_lastEditor != player || Draft is not { } draft)
        {
            return false;
        }

        bool isSame = draft.Hull.Data.SequenceEqual(hull.Data);
        Draft = isSame ? draft : draft with { Hull = hull, IsModified = true };
        return true;
    }

    private void Forget()
    {
        Draft = null;
        Editor = null;
        _lastEditor = null;
    }
}
