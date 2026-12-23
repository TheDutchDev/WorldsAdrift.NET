using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Islands;
using WorldsAdrift.Domain.World.Weather;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>Adds what does not belong to an island.</summary>
public sealed class PopulateWorld(WorldStage stage, IWorldAtlas atlas) : IEventHandler<WorldStarted>
{
    public void Handle(WorldStarted @event)
    {
        stage.Add(id => new GlobalEntity(id));
        foreach ((int number, WeatherWall wall) in atlas.Walls.Index())
        {
            stage.Add(id => new WallEntity(id, number, wall));
        }
    }
}
