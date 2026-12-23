using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;

namespace WorldsAdrift.Application.World.Handlers;

public sealed class OccupyEntity(Occupancy occupancy) : IEventHandler<EntityUsed>
{
    /// <summary>Using the same thing again ends it.</summary>
    public void Handle(EntityUsed @event)
    {
        if (@event.Session.Player.Using == @event.Target)
        {
            occupancy.End(@event.Session);
        }
        else
        {
            occupancy.Begin(@event.Session, @event.Target, @event.Purpose);
        }
    }
}
