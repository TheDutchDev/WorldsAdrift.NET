using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Shipbuilding;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Ships;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>Takes a part that no longer exists off its ship.</summary>
public sealed class ForgetShipPart(GameWorld world, Shipwright shipwright) : IEventHandler<EntityRemoved>
{
    public void Handle(EntityRemoved @event)
    {
        ShipPartEntity? part = world.Entities.OfType<ShipEntity>()
            .SelectMany(ship => ship.Parts)
            .FirstOrDefault(part => part.Id == @event.Entity);
        if (part is not null)
        {
            shipwright.Forget(part);
        }
    }
}
