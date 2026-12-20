using WorldsAdrift.Application.World.Shipbuilding;
using WorldsAdrift.Domain.Ships;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Ships;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>Puts the part that a player moves on a ship or on the ground.</summary>
public sealed class PlaceShipPart(
    WorldSessions sessions, GameWorld world, ILiftToolProtocol protocol, LiftTool tool, Shipwright shipwright)
    : PlayerRequestHandler(PlayerComponents.Building, sessions)
{
    protected override void Handle(PlayerSession session, ComponentPayload update)
    {
        PlayerEntity player = session.Player;
        foreach (AttachRequest request in protocol.ReadAttached(update))
        {
            Attach(player, request);
        }

        foreach (DropRequest request in protocol.ReadDropped(update))
        {
            if (tool.Release(player) is { CanBeMoved: true } part && tool.ShipyardFor(player, request.Position) is not null)
            {
                shipwright.Drop(part, request.Position, request.Rotation);
            }
        }

        if (protocol.ReadCancelled(update))
        {
            tool.Release(player);
        }
    }

    private void Attach(PlayerEntity player, AttachRequest request)
    {
        WorldEntity? parent = world.Find(request.Parent);
        ShipEntity? ship = parent as ShipEntity ?? (parent as ShipPartEntity)?.Attachment?.Ship;
        if (tool.Release(player) is not { CanBeMoved: true } part
            || ship?.Dock is not { } shipyard || !shipyard.IsMember(player) || parent == part || HasCore(ship, part))
        {
            return;
        }

        if (request.Corners.Count > 0 && part.Type.Kind == ShipPartKind.Deck)
        {
            part.Reshape(request.Corners);
        }

        shipwright.Attach(part, ship, parent!, request.OnParent, request.OnShip);
    }

    /// <summary>A ship has room for one core.</summary>
    private static bool HasCore(ShipEntity ship, ShipPartEntity part) =>
        part.Type.Kind == ShipPartKind.Core && ship.Parts.Any(other => other != part && other.Type.Kind == ShipPartKind.Core);
}
