using Microsoft.Extensions.Logging;
using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Inventories;
using WorldsAdrift.Application.World.Scanning;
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
    GameWorld world,
    ILogger<EnterWorld> logger)
    : IEventHandler<ClientConnected>, IEventHandler<PrefabLoaded>
{
    public void Handle(ClientConnected @event)
    {
        PlayerEntity player = stage.Add(id => world.CreatePlayer(
            id,
            @event.Character,
            inventories.Load(@event.Character),
            knowledge.Find(@event.Character.Uid) ?? new Knowledge(),
            hullDesigns.Find(@event.Character.Uid) ?? new HullDesigns(hulls.StandardDesigns)));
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
