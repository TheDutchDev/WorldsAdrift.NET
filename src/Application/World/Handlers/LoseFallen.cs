using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Shipbuilding;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Ships;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>What falls out of the world is gone.</summary>
public sealed class LoseFallen(GameWorld world, WorldStage stage, Shipwright shipwright) : IEventHandler<SecondPassed>
{
    public void Handle(SecondPassed @event)
    {
        foreach (WorldEntity entity in world.Entities.Where(entity => entity.Position.Y < GameWorld.LowestPlace).ToArray())
        {
            switch (entity)
            {
                case ShipEntity ship:
                    shipwright.Dismantle(ship);
                    break;
                case BagEntity or ShipPartEntity { Attachment: null }:
                    stage.Remove(entity);
                    break;
            }
        }
    }
}
