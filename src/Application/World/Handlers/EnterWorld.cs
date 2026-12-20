using Microsoft.Extensions.Logging;
using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Inventories;
using WorldsAdrift.Application.World.Scanning;
using WorldsAdrift.Application.World.Travelling;
using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.Ships;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>Lets a connecting client load the prefabs first, and then shows it the world.</summary>
public sealed class EnterWorld(
    WorldStage stage,
    WorldSessions sessions,
    PlayerInventories inventories,
    IKnowledgeRepository knowledge,
    IHullDesignRepository hullDesigns,
    IHullCatalog hulls,
    IWhereaboutsRepository whereabouts,
    Arrivals arrivals,
    GameWorld world,
    ILogger<EnterWorld> logger)
    : IEventHandler<ClientConnected>, IEventHandler<PrefabLoaded>
{
    public void Handle(ClientConnected @event)
    {
        Whereabouts? last = whereabouts.Find(@event.Character.Uid);
        WorldPosition arrival = arrivals.Resume(last);
        PlayerEntity player = stage.Add(id => new PlayerEntity(
            id,
            @event.Character,
            arrival,
            inventories.Load(@event.Character),
            knowledge.Find(@event.Character.Uid) ?? new Knowledge(),
            hullDesigns.Find(@event.Character.Uid) ?? new HullDesigns(hulls.StandardDesigns))
        {
            HasLeftHaven = last?.HasLeftHaven ?? !world.StartingIsland.Island.IsHaven,
        });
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
