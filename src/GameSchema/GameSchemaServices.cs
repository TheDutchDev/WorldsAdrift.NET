using Microsoft.Extensions.DependencyInjection;
using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Crafting;
using WorldsAdrift.Application.World.HotBars;
using WorldsAdrift.Application.World.Inventories;
using WorldsAdrift.Application.World.Leaving;
using WorldsAdrift.Application.World.Resources;
using WorldsAdrift.GameSchema.Resources;
using WorldsAdrift.GameSchema.Crafting;
using WorldsAdrift.GameSchema.Items;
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
        .AddSingleton<IComponentTemplates, ResourceTemplates>()
        .AddSingleton<IComponentTemplates, TreeTemplates>()
        .AddSingleton<IComponentTemplates, FuelTemplates>()
        .AddSingleton<IComponentTemplates, EnvironmentTemplates>()
        .AddSingleton<ComponentTemplateCatalog>()
        .AddSingleton<IComponentStore, GameComponentStore>()
        .AddSingleton<SlottedMaterials>()
        .AddSingleton<IInventoryProtocol, InventoryProtocol>()
        .AddSingleton<ICraftingProtocol, CraftingProtocol>()
        .AddSingleton<IHotBarProtocol, HotBarProtocol>()
        .AddSingleton<IInteractionProtocol, InteractionProtocol>()
        .AddSingleton<ISalvagerProtocol, SalvagerProtocol>()
        .AddSingleton<ITreeProtocol, TreeProtocol>()
        .AddSingleton<IMetalDepositProtocol, MetalDepositProtocol>()
        .AddSingleton<ILodgingProtocol, LodgingProtocol>()
        .AddSingleton<ILeaveProtocol, LeaveProtocol>()
        .AddSingleton<IPingProtocol, PingProtocol>()
        .AddSingleton<IHeartbeat, Heartbeat>()
        .AddSingleton<IReferenceData, ReferenceData>();
}
