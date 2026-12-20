using Microsoft.Extensions.DependencyInjection;
using WorldsAdrift.Application.Accounts;
using WorldsAdrift.Application.Characters;
using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Handlers;
using WorldsAdrift.Application.World.Inventories;
using WorldsAdrift.Application.World.Resources;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application;

public static class ApplicationServices
{
    public static IServiceCollection AddLobby(this IServiceCollection services, CharacterOptions options) => services
        .AddSingleton(options)
        .AddSingleton<ISessionStore, InMemorySessionStore>()
        .AddSingleton<CharacterService>();

    public static IServiceCollection AddWorld(
        this IServiceCollection services, WorldOptions options, ResourceOptions resources) => services
        .AddSingleton(new GameWorld(new Prefab(options.IslandPrefab), options.SpawnPoint))
        .AddSingleton<WorldSessions>()
        .AddSingleton<StartingKit>()
        .AddSingleton<PlayerInventories>()
        .AddSingleton<WorldStage>()
        .AddSingleton<InventoryKeeper>()
        .AddSingleton<ResourceNursery>()
        .AddSingleton<PopulateIsland>()
        .AddSingleton<FellTree>()
        .AddSingleton(options)
        .AddSingleton(resources)
        .AddSingleton<IEventHandler<WorldStarted>>(provider => provider.GetRequiredService<PopulateIsland>())
        .AddSingleton<IEventHandler<RegrowthDue>>(provider => provider.GetRequiredService<PopulateIsland>())
        .AddSingleton<IEventHandler<ClientConnected>, EnterWorld>()
        .AddSingleton<IEventHandler<PhysicsConnected>, AdmitPhysics>()
        .AddSingleton<IEventHandler<PrefabLoaded>, EnterWorld>()
        .AddSingleton<IEventHandler<ComponentsWanted>, ReportMissingComponents>()
        .AddSingleton<IEventHandler<ComponentUpdateReceived>, ApplyComponentUpdate>()
        .AddSingleton<IEventHandler<ComponentUpdateReceived>, AnswerReferenceDataRequest>()
        .AddSingleton<IEventHandler<ComponentUpdateReceived>, ChangeInventory>()
        .AddSingleton<IEventHandler<ComponentUpdateReceived>, ChangeWorkbench>()
        .AddSingleton<IEventHandler<ComponentUpdateReceived>, SelectHotBarSlot>()
        .AddSingleton<IEventHandler<ComponentUpdateReceived>, ReadInteraction>()
        .AddSingleton<IEventHandler<ComponentUpdateReceived>, FollowTreeAim>()
        .AddSingleton<IEventHandler<ComponentUpdateReceived>, ReadSalvager>()
        .AddSingleton<IEventHandler<ComponentUpdateReceived>>(provider => provider.GetRequiredService<FellTree>())
        .AddSingleton<IEventHandler<TreeRegrowthDue>>(provider => provider.GetRequiredService<FellTree>())
        .AddSingleton<IEventHandler<EntityShot>, CutTree>()
        .AddSingleton<IEventHandler<EntityShot>, GatherResource>()
        .AddSingleton<IEventHandler<EntityShot>, BreakMetalDeposit>()
        .AddSingleton<IEventHandler<EntityUsed>, PickUpEntity>()
        .AddSingleton<IEventHandler<DebrisDue>, RemoveDebris>()
        .AddSingleton<IEventHandler<ComponentUpdateReceived>, AnswerLeaveRequests>()
        .AddSingleton<IEventHandler<ComponentUpdateReceived>, AnswerPings>()
        .AddSingleton<HoldSelectedItem>()
        .AddSingleton<IEventHandler<HotBarSlotSelected>>(provider => provider.GetRequiredService<HoldSelectedItem>())
        .AddSingleton<IEventHandler<InventoryChanged>>(provider => provider.GetRequiredService<HoldSelectedItem>())
        .AddSingleton<IEventHandler<CraftingDue>, FinishCrafting>()
        .AddSingleton<IEventHandler<CharacterDeleted>>(provider => provider.GetRequiredService<PlayerInventories>())
        .AddSingleton<IEventHandler<HeartbeatDue>, SendHeartbeats>()
        .AddSingleton<IEventHandler<ClientDisconnected>, LeaveWorld>();
}
