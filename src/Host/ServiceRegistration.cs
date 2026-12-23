using WorldsAdrift.Api;
using WorldsAdrift.Application;
using WorldsAdrift.Application.Characters;
using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.Social;
using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Creatures;
using WorldsAdrift.Application.World.Inventories;
using WorldsAdrift.Application.World.Physics;
using WorldsAdrift.Application.World.Questing;
using WorldsAdrift.Application.World.Resources;
using WorldsAdrift.Application.World.Scanning;
using WorldsAdrift.Application.World.Travelling;
using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.Crafting;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.Ships;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Creatures;
using WorldsAdrift.Domain.World.Islands;
using WorldsAdrift.Domain.World.Lore;
using WorldsAdrift.Domain.World.Physics;
using WorldsAdrift.Domain.World.Placed;
using WorldsAdrift.Domain.World.Resources;
using WorldsAdrift.Domain.World.Ships;
using WorldsAdrift.Domain.World.Turrets;
using WorldsAdrift.GameFiles;
using WorldsAdrift.GameSchema;
using WorldsAdrift.Host.World;
using WorldsAdrift.Persistence;
using WorldsAdrift.Persistence.Catalogue;
using WorldsAdrift.Physics;
using WorldsAdrift.Transport;

namespace WorldsAdrift.Host;

internal static class ServiceRegistration
{
    public static IServiceCollection AddLobbyServer(this IServiceCollection services, IConfiguration configuration) => services
        .AddSingleton<IEventBus, InProcessEventBus>()
        .AddLobby(configuration.GetSection("Characters").Get<CharacterOptions>() ?? new CharacterOptions())
        .AddSingleton(configuration.GetSection("Deployment").Get<DeploymentOptions>() ?? new DeploymentOptions())
        .AddSingleton<ICharacterRosterRepository>(_ =>
            new JsonCharacterRosterRepository(configuration["Storage:CharacterFile"] ?? "data/characters.json"))
        .AddSingleton<ISocialRepository>(_ => new JsonSocialRepository(configuration["Storage:SocialFile"] ?? "data/social.json"))
        .AddSingleton<SocialResponses>()
        .AddSingleton(TimeProvider.System)
        .AddExceptionHandler<RefusalHandler>()
        .AddProblemDetails();

    public static IServiceCollection AddWorldServer(this IServiceCollection services, IConfiguration configuration) => services
        .AddWorld(
            configuration.GetSection("World").Get<WorldOptions>() ?? new WorldOptions(),
            configuration.GetSection("Resources").Get<ResourceOptions>() ?? new ResourceOptions(),
            configuration.GetSection("Creatures").Get<CreatureOptions>() ?? new CreatureOptions())
        .AddGameSchema()
        .AddSingleton<IItemCatalog, ItemCatalog>()
        .AddSingleton<IShipPartCatalog, ShipPartCatalog>()
        .AddSingleton<ISchematicCatalog, SchematicCatalog>()
        .AddSingleton<IDesignCatalog, DesignCatalog>()
        .AddSingleton<IKnowledgeTree, KnowledgeTree>()
        .AddSingleton<ITreeCatalog, TreeCatalog>()
        .AddSingleton<IRockCatalog, RockCatalog>()
        .AddSingleton<IBodyCatalog, BodyCatalog>()
        .AddSingleton<ISpeciesCatalog, SpeciesCatalog>()
        .AddSingleton<ITurretCatalog, TurretCatalog>()
        .AddSingleton<IWorldAtlas, WorldAtlas>()
        .AddSingleton<IIslandTerrain>(_ => new IslandTerrain(GameDirectory.Find(configuration)))
        .AddSingleton<IPhysicsEngine, BepuPhysicsEngine>()
        .AddSingleton<ItemReader>()
        .AddSingleton<IInventoryRepository>(provider => new JsonInventoryRepository(
            configuration["Storage:InventoryFile"] ?? "data/inventories.json", provider.GetRequiredService<ItemReader>()))
        .AddSingleton<IPlacedItemRepository>(provider => new JsonPlacedItemRepository(
            configuration["Storage:PlacedItemFile"] ?? "data/placed-items.json", provider.GetRequiredService<ItemReader>()))
        .AddSingleton<IBagRepository>(provider => new JsonBagRepository(
            configuration["Storage:BagFile"] ?? "data/bags.json", provider.GetRequiredService<ItemReader>()))
        .AddSingleton<IWhereaboutsRepository>(_ =>
            new JsonWhereaboutsRepository(configuration["Storage:WhereaboutsFile"] ?? "data/whereabouts.json"))
        .AddSingleton<IQuestRepository>(_ => new JsonQuestRepository(configuration["Storage:QuestFile"] ?? "data/quests.json"))
        .AddSingleton<INoteRepository>(_ => new JsonNoteRepository(configuration["Storage:NoteFile"] ?? "data/notes.json"))
        .AddSingleton<ILoreLibrary>(_ => new JsonLoreLibrary(configuration["Storage:LoreFile"] ?? "data/lore.json"))
        .AddSingleton<ILootCatalog, LootCatalog>()
        .AddSingleton<IHullCatalog, HullCatalog>()
        .AddSingleton<IBlueprintRepository>(provider => new JsonBlueprintRepository(
            configuration["Storage:BlueprintFile"] ?? "data/blueprints.json",
            provider.GetRequiredService<ItemReader>(),
            provider.GetRequiredService<IShipPartCatalog>()))
        .AddSingleton<IHullDesignRepository>(_ =>
            new JsonHullDesignRepository(configuration["Storage:HullDesignFile"] ?? "data/hull-designs.json"))
        .AddSingleton<IShipRepository>(provider => new JsonShipRepository(
            configuration["Storage:ShipFile"] ?? "data/ships.json",
            provider.GetRequiredService<ItemReader>(),
            provider.GetRequiredService<IShipPartCatalog>()))
        .AddSingleton<IKnowledgeRepository>(provider => new JsonKnowledgeRepository(
            configuration["Storage:KnowledgeFile"] ?? "data/knowledge.json",
            provider.GetRequiredService<ISchematicCatalog>(),
            provider.GetRequiredService<IShipPartCatalog>()))
        .AddWorldTransport(configuration.GetSection("Transport").Get<TransportOptions>() ?? new TransportOptions())
        .AddSingleton<WorldEventQueue>()
        .AddSingleton<IWorldEventQueue>(provider => provider.GetRequiredService<WorldEventQueue>())
        .AddHostedService(provider => provider.GetRequiredService<WorldEventQueue>())
        .AddHostedService<WorldStarter>()
        .AddHostedService<HeartbeatTimer>()
        .AddSingleton(configuration.GetSection("Physics").Get<PhysicsOptions>() ?? new PhysicsOptions())
        .AddHostedService<PhysicsTimer>();
}
