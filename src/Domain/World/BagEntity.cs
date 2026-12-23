using System.Numerics;
using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.World.Physics;

namespace WorldsAdrift.Domain.World;

/// <summary>What a player carried and lost. It disappears once it is empty.</summary>
public sealed class BagEntity(EntityId id, CharacterUid owner, Inventory contents, WorldPosition position)
    : WorldEntity(id, new Prefab("Bag"), position), IContainer, IPhysicalBody
{
    private const float Mass = 20;
    private const float Drag = 0.5f;
    private const float Friction = 0.8f;

    private static readonly CollisionPart Block =
        new(CollisionShape.Box, new Vector3(0, 0.2f, 0), Quaternion.Identity, new Vector3(0.6f, 0.4f, 0.6f));

    /// <summary>Has room for the backpack, and for the belt below it.</summary>
    public static InventoryGrid Grid { get; } = new(InventoryGrid.Personal.Width, InventoryGrid.Personal.Height - 1);

    public CharacterUid Owner { get; } = owner;

    public Inventory Contents { get; } = contents;

    public PlayerEntity? User { get; set; }

    /// <summary>Whether nobody but its owner can open it.</summary>
    public bool IsReserved { get; set; }

    public BodyModel Body => new("bag", Mass, Drag, Friction, [Block]);

    public bool IsFreeFor(PlayerEntity player) => User is null && (!IsReserved || player.Character.Uid == Owner);
}
