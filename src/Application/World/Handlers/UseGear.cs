using WorldsAdrift.Application.World.Inventories;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>Keeps track of the gear that is in use, because that is when it wears out.</summary>
public sealed class UseGear(WorldSessions sessions, IGearProtocol protocol, InventoryKeeper keeper)
    : PlayerRequestHandler(PlayerComponents.Gear, sessions)
{
    protected override void Handle(PlayerSession session, ComponentPayload update)
    {
        bool isChanged = false;
        foreach ((WearableSlot slot, bool isActive) in protocol.ReadUse(update))
        {
            isChanged |= session.Player.Inventory.Activate(slot, isActive);
        }

        if (isChanged)
        {
            keeper.Commit(session);
        }
    }
}
