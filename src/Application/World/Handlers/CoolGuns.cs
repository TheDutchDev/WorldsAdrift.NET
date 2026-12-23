using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Shooting;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Ships.Guns;

namespace WorldsAdrift.Application.World.Handlers;

public sealed class CoolGuns(GameWorld world, WorldStage stage, IGunProtocol protocol) : IEventHandler<SecondPassed>
{
    public void Handle(SecondPassed @event)
    {
        foreach (GunEntity gun in world.Entities.OfType<GunEntity>())
        {
            if (gun.Heat.Fall(@event.Elapsed))
            {
                stage.Update(gun, protocol.DescribeHeat(gun));
            }
        }
    }
}
