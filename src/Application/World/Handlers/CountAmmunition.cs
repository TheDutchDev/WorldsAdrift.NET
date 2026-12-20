using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Shooting;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>Keeps the client informed about how often the firearm in the player's hand can still shoot.</summary>
public sealed class CountAmmunition(WorldStage stage, IFirearmProtocol protocol)
    : IEventHandler<HotBarSlotSelected>, IEventHandler<InventoryChanged>
{
    public void Handle(HotBarSlotSelected @event) => Refresh(@event.Session.Player);

    public void Handle(InventoryChanged @event) => Refresh(@event.Session.Player);

    private void Refresh(PlayerEntity player)
    {
        int? bullets = player.SelectedItem?.Stack.Type.Firearm is { } firearm ? player.Inventory.Count(firearm.Ammunition) : null;
        if (bullets != player.Ammunition)
        {
            player.Ammunition = bullets;
            stage.Update(player, protocol.DescribeAmmunition(bullets));
        }
    }
}
