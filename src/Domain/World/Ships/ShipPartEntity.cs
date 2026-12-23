using System.Numerics;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.Ships;
using WorldsAdrift.Domain.World.Physics;
using WorldsAdrift.Domain.World.Resources;

namespace WorldsAdrift.Domain.World.Ships;

/// <summary>A part that lies somewhere or is attached to a ship.</summary>
public class ShipPartEntity(EntityId id, ShipPart part, WorldPosition position, Quaternion rotation)
    : WorldEntity(id, new Prefab(part.Prefab), position, rotation), IPhysicalBody, ISalvageable
{
    /// <summary>Clients only look at a new position when time has passed.</summary>
    private static readonly TimeSpan TimeToMove = TimeSpan.FromMilliseconds(50);

    private ShipPart _part = part;

    /// <summary>What has to be remembered to make the same part again.</summary>
    public virtual ShipPart Part => _part with { Damage = Condition.Damage };

    public ShipPartType Type => _part.Type;

    /// <summary>The space it takes, seen from the part itself.</summary>
    public CollisionPart Space { get; private set; } = SpaceOf(part);

    /// <summary>The middle of the space it takes. Its position is often at its edge.</summary>
    public WorldPosition Middle => Position + Vector3.Transform(Space.Position, Rotation);

    public override Condition Condition { get; } = new(part.Toughness, part.Damage);

    /// <summary>Null when it is loose.</summary>
    public Attachment? Attachment { get; private set; }

    /// <summary>Only for a part that is attached to a ship.</summary>
    public LocalPlace PlaceOnShip => Attachment?.OnShip ?? throw new InvalidOperationException("The part is not attached to a ship.");

    /// <summary>Where a player goes who uses it, seen from the part. Null when that player stays in place.</summary>
    public virtual LocalPlace? PlaceForUser => null;

    /// <summary>The player who is moving it with the lift tool.</summary>
    public PlayerEntity? Carrier { get; set; }

    public BodyModel Body => Part.Body;

    public override WorldPosition Position => Attachment is { } attachment
        ? attachment.Ship.Position + Vector3.Transform(attachment.OnShip.Position, attachment.Ship.Rotation)
        : base.Position;

    public override Quaternion Rotation => Attachment is { } attachment
        ? attachment.Ship.Rotation * attachment.OnShip.Rotation
        : base.Rotation;

    public override WorldEntity? Anchor => Attachment?.Ship;

    /// <summary>The salvage tool takes it apart, one material at a time.</summary>
    public ItemStack? Yield => CanBeMoved ? Dye.Strip(Part.Materials[^1]) : null;

    /// <summary>Whether the part can be taken away without anything else being lost or falling.</summary>
    public bool CanBeMoved =>
        Carrier is null
        && !IsInUse
        && Attachment is null or { Ship: { Dock: not null, IsDissolving: false } }
        && Attachment?.Ship.PartsOn(this).Any() != true;

    protected virtual bool IsInUse => false;

    public bool Salvage()
    {
        _part = _part with { Materials = [.. _part.Materials.SkipLast(1)] };
        return _part.Materials.Count > 0;
    }

    /// <summary>A deck takes the shape of the hole it is put in.</summary>
    public void Reshape(IReadOnlyList<Vector3> corners)
    {
        _part = _part with { Corners = corners };
        Space = SpaceOf(_part);
    }

    private static CollisionPart SpaceOf(ShipPart part) => CollisionPart.Around([.. part.Shape.SelectMany(piece => piece.Corners)]);

    internal void AttachTo(Attachment attachment)
    {
        Attachment = attachment;
        MoveTo(Position, Rotation, TimeToMove);
    }

    internal void Detach(WorldPosition position, Quaternion rotation)
    {
        Attachment = null;
        MoveTo(position, rotation, TimeToMove);
    }
}
