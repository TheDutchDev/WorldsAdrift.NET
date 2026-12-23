using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Surviving;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Ships;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>A reviver only works on a ship, so its owner has to know when it comes off or is put back.</summary>
public sealed class ReportReviver(GameWorld world, Revivers revivers) : IEventHandler<CameLoose>, IEventHandler<EntityFixed>
{
    public void Handle(CameLoose @event) => Report(world.Find(@event.Entity));

    public void Handle(EntityFixed @event) => Report(@event.Entity);

    private void Report(WorldEntity? entity)
    {
        if (entity is ReviverEntity reviver)
        {
            revivers.Report(reviver);
        }
    }
}
