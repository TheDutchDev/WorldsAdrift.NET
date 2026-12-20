using Microsoft.Extensions.Logging;
using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;

namespace WorldsAdrift.Application.World.Handlers;

public sealed class AdmitPhysics(WorldStage stage, ILogger<AdmitPhysics> logger) : IEventHandler<PhysicsConnected>
{
    public void Handle(PhysicsConnected @event)
    {
        stage.Open(new PhysicsSession(@event.Client));
        logger.LogInformation("The physics program is connected.");
    }
}
