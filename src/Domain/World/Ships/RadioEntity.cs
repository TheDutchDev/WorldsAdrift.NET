using System.Numerics;
using WorldsAdrift.Domain.Ships;

namespace WorldsAdrift.Domain.World.Ships;

/// <summary>With its headphones on, a player can talk to the alliance.</summary>
public sealed class RadioEntity(EntityId id, ShipPart part, WorldPosition position, Quaternion rotation)
    : ShipPartEntity(id, part, position, rotation)
{
    /// <summary>Who wears the headphones.</summary>
    public PlayerEntity? User { get; private set; }

    /// <summary>Puts the headphones on or back. Returns false when someone else wears them.</summary>
    public bool Toggle(PlayerEntity player)
    {
        if (User is not null && User != player)
        {
            return false;
        }

        User = User is null ? player : null;
        return true;
    }
}
