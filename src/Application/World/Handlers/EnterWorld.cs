using Microsoft.Extensions.Logging;
using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Shipbuilding;
using WorldsAdrift.Application.World.Travelling;
using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>Lets a connecting client load the prefabs first, and then shows it the world.</summary>
public sealed class EnterWorld(
    WorldStage stage,
    WorldSessions sessions,
    PlayerFactory players,
    Fleet fleet,
    Logbook logbook,
    Arrivals arrivals,
    GameWorld world,
    ILogger<EnterWorld> logger)
    : IEventHandler<ClientConnected>, IEventHandler<PrefabLoaded>
{
    public void Handle(ClientConnected @event)
    {
        fleet.Recall(@event.Character.Uid);
        Whereabouts? last = logbook.Read(@event.Character.Uid);
        WorldPosition arrival = arrivals.Resume(last);
        bool hasLeftHaven = last?.HasLeftHaven ?? !world.StartingIsland.Island.IsHaven;
        PlayerEntity player = stage.Add(id => players.Create(id, @event.Character, arrival, hasLeftHaven));
        stage.Open(new PlayerSession(@event.Client, player));
        logger.LogInformation("{Name} is entering the world as entity {Entity}.", @event.Character.Name, player.Id.Value);
    }

    public void Handle(PrefabLoaded @event)
    {
        if (sessions.Find(@event.Client) is { } session)
        {
            stage.CompleteLoading(session, @event.Prefab);
        }
    }
}
