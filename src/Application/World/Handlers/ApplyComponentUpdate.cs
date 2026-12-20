using Microsoft.Extensions.Logging;
using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>Takes over what a client changes, and shows it to the other clients.</summary>
public sealed class ApplyComponentUpdate(
    WorldSessions sessions, WorldStage stage, IComponentStore components, ILogger<ApplyComponentUpdate> logger)
    : IEventHandler<ComponentUpdateReceived>
{
    public void Handle(ComponentUpdateReceived @event)
    {
        if (!sessions.TryGet(@event.Client, out WorldSession? session))
        {
            return;
        }

        if (session.FindEntity(@event.Entity) is not { } entity || !MayChange(session, entity, @event.Update.Id))
        {
            logger.LogWarning("Client {Client} may not change component {Component} of entity {Entity}.",
                @event.Client.Value, @event.Update.Id.Value, @event.Entity.Value);
            return;
        }

        stage.Relay(session, entity, @event.Update);
    }

    private bool MayChange(WorldSession session, WorldEntity entity, ComponentId component) =>
        session.RoleFor(entity) is { } role && components.OwnedBy(role, entity).Contains(component);
}
