using System.Numerics;
using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.Crafting;
using WorldsAdrift.Domain.Ships;
using WorldsAdrift.Domain.World.Placed;

namespace WorldsAdrift.Domain.World.Ships;

/// <summary>Here players draw hulls, build them, and attach parts to the ship that is docked.</summary>
public sealed class ShipyardEntity(EntityId id, PlacedItem origin) : StationEntity(id, origin, CraftingPlace.Shipyard)
{
    /// <summary>Within this distance in metres, parts can be moved and ships can dock.</summary>
    public const float Range = 35;

    private const float HeightOfShip = 3;

    private readonly HashSet<CharacterUid> _members = [.. origin.Members];
    private PlayerEntity? _lastEditor;

    /// <summary>Those who may use it.</summary>
    public IReadOnlyCollection<CharacterUid> Members => _members;

    public ShipEntity? DockedShip { get; private set; }

    public HullDraft? Draft { get; private set; }

    /// <summary>Who is changing the draft.</summary>
    public PlayerEntity? Editor { get; private set; }

    protected override bool IsInUse => base.IsInUse || DockedShip is not null;

    public override PlacedItem ToPlacedItem() => base.ToPlacedItem() with { Members = [.. _members] };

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

    /// <summary>Shows a design of the player who uses the shipyard, and prepares to build it.</summary>
    public bool Load(PlayerEntity player, int slot)
    {
        if (User != player || DockedShip is not null || player.HullDesigns.InSlot(slot) is not { } design
            || !Open(player).Select(FrameRecipe.For(design)))
        {
            return false;
        }

        Draft = new HullDraft(player, slot, design.Hull, IsModified: false);
        return true;
    }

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
        Draft is { } draft && draft.Owner == player && player.HullDesigns.Redraw(slot, draft.Hull) && Load(player, slot);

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
