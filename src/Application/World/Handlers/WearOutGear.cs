using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Inventories;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>Gear does not drop when someone dies. It breaks after it was used for long enough.</summary>
public sealed class WearOutGear(WorldSessions sessions, InventoryKeeper keeper) : IEventHandler<SecondPassed>
{
    /// <summary>The client counts for itself, so it only has to hear about gear that broke.</summary>
    public void Handle(SecondPassed @event)
    {
        int seconds = (int)Math.Round(@event.Elapsed.TotalSeconds);
        foreach (PlayerSession session in sessions.All.Where(session => session.Player.Inventory.WearGear(seconds)))
        {
            keeper.Commit(session);
        }
    }
}
