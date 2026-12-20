using Microsoft.Extensions.Logging;
using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>Clients receive every supported component with the entity, so a request only shows what is still to be built.</summary>
public sealed class ReportMissingComponents(WorldSessions sessions, IComponentStore components, ILogger<ReportMissingComponents> logger)
    : IEventHandler<ComponentsWanted>
{
    public void Handle(ComponentsWanted @event)
    {
        if (!sessions.TryGet(@event.Client, out WorldSession? session) || session.FindEntity(@event.Entity) is not { } entity)
        {
            return;
        }

        foreach (ComponentId component in @event.Components.Where(component => !components.Supports(entity, component)))
        {
            logger.LogWarning("{Prefab} wants component {Component}, which is not supported yet.", entity.Prefab.Name, component.Value);
        }
    }
}
