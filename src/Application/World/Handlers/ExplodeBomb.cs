using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Shooting;
using WorldsAdrift.Domain.World.Mounted;

namespace WorldsAdrift.Application.World.Handlers;

public sealed class ExplodeBomb(WorldStage stage, Explosives explosives) : IEventHandler<FuseSpent>
{
    public void Handle(FuseSpent @event)
    {
        BombEntity bomb = @event.Bomb;
        if (stage.Contains(bomb))
        {
            explosives.Explode(bomb, new Strike(bomb.Mount.Parent, bomb.Position));
        }
    }
}
