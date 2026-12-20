using WorldsAdrift.Api;
using WorldsAdrift.Application;
using WorldsAdrift.Application.Characters;
using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Inventories;
using WorldsAdrift.Application.World.Resources;
using WorldsAdrift.Domain.Crafting;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.World.Islands;
using WorldsAdrift.Domain.World.Resources;
using WorldsAdrift.GameSchema;
using WorldsAdrift.Host.World;
using WorldsAdrift.Persistence;
using WorldsAdrift.Persistence.Catalogue;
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
        .AddExceptionHandler<RefusalHandler>()
        .AddProblemDetails();

    public static IServiceCollection AddWorldServer(this IServiceCollection services, IConfiguration configuration) => services
        .AddWorld(
            configuration.GetSection("World").Get<WorldOptions>() ?? new WorldOptions(),
            configuration.GetSection("Resources").Get<ResourceOptions>() ?? new ResourceOptions())
        .AddGameSchema()
        .AddSingleton<IItemCatalog, ItemCatalog>()
        .AddSingleton<ISchematicCatalog, SchematicCatalog>()
        .AddSingleton<ITreeCatalog, TreeCatalog>()
        .AddSingleton<IIslandLayouts, IslandLayouts>()
        .AddSingleton<IInventoryRepository>(provider => new JsonInventoryRepository(
            configuration["Storage:InventoryFile"] ?? "data/inventories.json", provider.GetRequiredService<IItemCatalog>()))
        .AddWorldTransport(configuration.GetSection("Transport").Get<TransportOptions>() ?? new TransportOptions())
        .AddSingleton<WorldEventQueue>()
        .AddSingleton<IWorldEventQueue>(provider => provider.GetRequiredService<WorldEventQueue>())
        .AddHostedService(provider => provider.GetRequiredService<WorldEventQueue>())
        .AddHostedService<WorldStarter>()
        .AddHostedService<HeartbeatTimer>();
}
