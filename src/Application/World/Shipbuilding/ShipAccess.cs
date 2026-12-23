using WorldsAdrift.Application.World.Shooting;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Ships;

namespace WorldsAdrift.Application.World.Shipbuilding;

/// <summary>Decides what players can do with parts of a ship that belongs to others. The client shows the same rules.</summary>
public sealed class ShipAccess(Truce truce)
{
    public bool Allows(PlayerEntity player, EntityUse use, WorldEntity target)
    {
        if (target is not ShipPartEntity { Attachment.Ship: { IsOwned: true } ship } part
            || ship.IsOwnedBy(player.Character.Uid)
            || part is ReviverEntity { Owner: null })
        {
            return true;
        }

        bool isLocked = part is IContainer
            && (part is ShipStorageEntity || use.Purpose == Purpose.OpenContents)
            && part.Condition.IsWorking;
        return !isLocked && (ship.Dock is { } shipyard ? shipyard.IsMember(player) : !truce.ProtectsPlayersAt(ship.Position));
    }
}
