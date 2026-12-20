using Microsoft.Extensions.DependencyInjection;
using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Chatting;
using WorldsAdrift.Application.World.Crafting;
using WorldsAdrift.Application.World.Creatures;
using WorldsAdrift.Application.World.Flying;
using WorldsAdrift.Application.World.HotBars;
using WorldsAdrift.Application.World.Inventories;
using WorldsAdrift.Application.World.Islands;
using WorldsAdrift.Application.World.Knowing;
using WorldsAdrift.Application.World.Leaving;
using WorldsAdrift.Application.World.Moving;
using WorldsAdrift.Application.World.Physics;
using WorldsAdrift.Application.World.Placing;
using WorldsAdrift.Application.World.Resources;
using WorldsAdrift.Application.World.Scanning;
using WorldsAdrift.Application.World.Shipbuilding;
using WorldsAdrift.Application.World.Shooting;
using WorldsAdrift.Application.World.Surviving;
using WorldsAdrift.Application.World.Travelling;
using WorldsAdrift.Application.World.Weather;
using WorldsAdrift.GameSchema.Crafting;
using WorldsAdrift.GameSchema.Creatures;
using WorldsAdrift.GameSchema.Items;
using WorldsAdrift.GameSchema.Resources;
using WorldsAdrift.GameSchema.Ships;
using WorldsAdrift.GameSchema.Templates;

namespace WorldsAdrift.GameSchema;

public static class GameSchemaServices
{
    public static IServiceCollection AddGameSchema(this IServiceCollection services) => services
        .AddSingleton<IComponentTemplates, IdentityTemplates>()
        .AddSingleton<IComponentTemplates, MovementTemplates>()
        .AddSingleton<IComponentTemplates, LifecycleTemplates>()
        .AddSingleton<IComponentTemplates, InventoryTemplates>()
        .AddSingleton<IComponentTemplates, CraftingTemplates>()
        .AddSingleton<IComponentTemplates, InteractionTemplates>()
        .AddSingleton<IComponentTemplates, HeldItemTemplates>()
        .AddSingleton<IComponentTemplates, ToolTemplates>()
        .AddSingleton<IComponentTemplates, ShipControlTemplates>()
        .AddSingleton<IComponentTemplates, SocialTemplates>()
        .AddSingleton<IComponentTemplates, IslandTemplates>()
        .AddSingleton<IComponentTemplates, GlobalTemplates>()
        .AddSingleton<IComponentTemplates, ShelterTemplates>()
        .AddSingleton<IComponentTemplates, ResourceTemplates>()
        .AddSingleton<IComponentTemplates, TreeTemplates>()
        .AddSingleton<IComponentTemplates, FuelTemplates>()
        .AddSingleton<IComponentTemplates, DatabankTemplates>()
        .AddSingleton<IComponentTemplates, EnvironmentTemplates>()
        .AddSingleton<IComponentTemplates, PlacedTemplates>()
        .AddSingleton<IComponentTemplates, ShipyardTemplates>()
        .AddSingleton<IComponentTemplates, ShipTemplates>()
        .AddSingleton<IComponentTemplates, ShipPartTemplates>()
        .AddSingleton<IComponentTemplates, CreatureTemplates>()
        .AddSingleton<ComponentTemplateCatalog>()
        .AddSingleton<IComponentStore, GameComponentStore>()
        .AddSingleton<SlottedMaterials>()
        .AddSingleton<IInventoryProtocol, InventoryProtocol>()
        .AddSingleton<ICraftingProtocol, CraftingProtocol>()
        .AddSingleton<IHotBarProtocol, HotBarProtocol>()
        .AddSingleton<IPlacingProtocol, PlacingProtocol>()
        .AddSingleton<IInteractionProtocol, InteractionProtocol>()
        .AddSingleton<ISalvagerProtocol, SalvagerProtocol>()
        .AddSingleton<ITreeProtocol, TreeProtocol>()
        .AddSingleton<IMetalDepositProtocol, MetalDepositProtocol>()
        .AddSingleton<ILodgingProtocol, LodgingProtocol>()
        .AddSingleton<ScannedDatabanks>()
        .AddSingleton<IScannerProtocol, ScannerProtocol>()
        .AddSingleton<IKnowledgeProtocol, KnowledgeProtocol>()
        .AddSingleton<IMotionProtocol, MotionProtocol>()
        .AddSingleton<IShipyardProtocol, ShipyardProtocol>()
        .AddSingleton<IShipProtocol, ShipProtocol>()
        .AddSingleton<IFlightProtocol, FlightProtocol>()
        .AddSingleton<IShipDeviceProtocol, ShipDeviceProtocol>()
        .AddSingleton<ILiftToolProtocol, LiftToolProtocol>()
        .AddSingleton<ILeaveProtocol, LeaveProtocol>()
        .AddSingleton<IMovementProtocol, MovementProtocol>()
        .AddSingleton<IHealthProtocol, HealthProtocol>()
        .AddSingleton<IHavenProtocol, HavenProtocol>()
        .AddSingleton<IIslandProtocol, IslandProtocol>()
        .AddSingleton<IChatProtocol, ChatProtocol>()
        .AddSingleton<IMealProtocol, MealProtocol>()
        .AddSingleton<IFirearmProtocol, FirearmProtocol>()
        .AddSingleton<ICreatureProtocol, CreatureProtocol>()
        .AddSingleton<IWeatherProtocol, WeatherProtocol>()
        .AddSingleton<IPingProtocol, PingProtocol>()
        .AddSingleton<IHeartbeat, Heartbeat>()
        .AddSingleton<IClientSettings, ClientSettings>()
        .AddSingleton<IReferenceData, ReferenceData>();
}
