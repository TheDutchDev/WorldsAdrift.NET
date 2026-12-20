using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>Adds what does not belong to an island.</summary>
public sealed class PopulateWorld(WorldStage stage) : IEventHandler<WorldStarted>
{
    public void Handle(WorldStarted @event) => stage.Add(id => new GlobalEntity(id));
}
