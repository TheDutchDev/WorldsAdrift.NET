using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Inventories;
using WorldsAdrift.Application.World.Surviving;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Handlers;

public sealed class EatMeal(
    WorldSessions sessions, WorldStage stage, IMealProtocol protocol, IHealthProtocol health, InventoryKeeper keeper)
    : IEventHandler<ComponentUpdateReceived>
{
    public void Handle(ComponentUpdateReceived @event)
    {
        if (@event.Update.Id != HeldItemComponents.Eating
            || sessions.Find(@event.Client) is not { Player: { Health.IsAlive: true, Held: { Item.Stack.Type.Meal: { } meal } held } player } session
            || held.Id != @event.Entity
            || !protocol.ReadBite(@event.Update)
            || player.Inventory.Take(held.Item.Id, amount: 1) is null)
        {
            return;
        }

        player.Health.Gain(meal.Health);
        stage.Update(player, health.Describe(player.Health));
        keeper.Commit(session);
        if (player.Held == held && player.SelectedItem is { } rest)
        {
            stage.Update(held, protocol.DescribeRest(rest.Stack.Amount));
        }
    }
}
