using Microsoft.Extensions.DependencyInjection;
using WorldsAdrift.Application.Accounts;
using WorldsAdrift.Application.Characters;
using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Flying;
using WorldsAdrift.Application.World.Handlers;
using WorldsAdrift.Application.World.Inventories;
using WorldsAdrift.Application.World.Knowing;
using WorldsAdrift.Application.World.Placing;
using WorldsAdrift.Application.World.Resources;
using WorldsAdrift.Application.World.Shipbuilding;
using WorldsAdrift.Application.World.Weather;
using WorldsAdrift.Domain.Crafting;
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
        .AddSingleton<Occupancy>()
        .AddSingleton<PlacedItems>()
        .AddSingleton<LootDealer>()
        .AddSingleton(Random.Shared)
        .AddSingleton<ResourceNursery>()
        .AddSingleton<PopulateIsland>()
        .AddSingleton(options)
        .AddSingleton(resources)
        .AddSingleton<IEventHandler<WorldStarted>>(provider => provider.GetRequiredService<PopulateIsland>())
        .AddSingleton<IEventHandler<RegrowthDue>>(provider => provider.GetRequiredService<PopulateIsland>())
        .AddSingleton<IEventHandler<ClientConnected>, EnterWorld>()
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
        .AddSingleton<IEventHandler<TreeRegrowthDue>, RegrowTree>()
        .AddSingleton<IEventHandler<ComponentUpdateReceived>, ReadScanner>()
        .AddSingleton<IEventHandler<EntityScanned>, ScanEntity>()
        .AddSingleton<IEventHandler<EntityScanned>, ScanDatabank>()
        .AddSingleton<Designer>()
        .AddSingleton<Teacher>()
        .AddSingleton<IEventHandler<ComponentUpdateReceived>, SpendKnowledge>()
        .AddSingleton<IEventHandler<ComponentUpdateReceived>, ForgetSchematic>()
        .AddSingleton<IEventHandler<CharacterDeleted>, ForgetKnowledge>()
        // Gathering comes first. Otherwise the shot that makes a piece small enough to take would take it as well.
        .AddSingleton<IEventHandler<EntityShot>, GatherResource>()
        .AddSingleton<IEventHandler<EntityShot>, CutTree>()
        .AddSingleton<IEventHandler<EntityShot>, BreakMetalDeposit>()
        .AddSingleton<IEventHandler<EntityUsed>, PickUpEntity>()
        .AddSingleton<IEventHandler<EntityUsed>, OccupyEntity>()
        .AddSingleton<IEventHandler<DebrisDue>, RemoveDebris>()
        .AddSingleton<TendStation>()
        .AddSingleton<IEventHandler<PlaceOccupied>>(provider => provider.GetRequiredService<TendStation>())
        .AddSingleton<IEventHandler<PlaceVacated>>(provider => provider.GetRequiredService<TendStation>())
        .AddSingleton<IEventHandler<WorldStarted>>(provider => provider.GetRequiredService<PlacedItems>())
        .AddSingleton<IEventHandler<ContentsChanged>>(provider => provider.GetRequiredService<PlacedItems>())
        .AddSingleton<IEventHandler<EntityRemoved>>(provider => provider.GetRequiredService<PlacedItems>())
        .AddSingleton<StockChests>()
        .AddSingleton<IEventHandler<WorldStarted>>(provider => provider.GetRequiredService<StockChests>())
        .AddSingleton<IEventHandler<PlaceVacated>>(provider => provider.GetRequiredService<StockChests>())
        .AddSingleton<IEventHandler<ChestDue>>(provider => provider.GetRequiredService<StockChests>())
        .AddSingleton<Shipwright>()
        .AddSingleton<LiftTool>()
        .AddSingleton<Fleet>()
        .AddSingleton<IEventHandler<EntityRemoved>, ForgetShipPart>()
        .AddSingleton<IEventHandler<WorldStarted>>(provider => provider.GetRequiredService<Fleet>())
        .AddSingleton<IEventHandler<ShipsChanged>>(provider => provider.GetRequiredService<Fleet>())
        .AddSingleton<IEventHandler<EntityRemoved>>(provider => provider.GetRequiredService<Fleet>())
        .AddSingleton<IEventHandler<ContentsChanged>>(provider => provider.GetRequiredService<Fleet>())
        .AddSingleton<IEventHandler<PlaceOccupied>, AdmitToShipyard>()
        .AddSingleton<IEventHandler<ComponentUpdateReceived>, DesignHull>()
        .AddSingleton<IEventHandler<CharacterDeleted>, ForgetHullDesigns>()
        .AddSingleton<IEventHandler<ProductBuilt>, BuildShip>()
        .AddSingleton<IEventHandler<ProductBuilt>, DeliverShipPart>()
        .AddSingleton<IEventHandler<ComponentUpdateReceived>, LiftShipPart>()
        .AddSingleton<IEventHandler<ComponentUpdateReceived>, PlaceShipPart>()
        .AddSingleton<IEventHandler<ShipReclaimed>, ReclaimShip>()
        .AddSingleton<FollowBodies>()
        .AddSingleton<IEventHandler<ObstacleChanged>>(provider => provider.GetRequiredService<FollowBodies>())
        .AddSingleton<IEventHandler<CameLoose>>(provider => provider.GetRequiredService<FollowBodies>())
        .AddSingleton<IEventHandler<EntityFixed>>(provider => provider.GetRequiredService<FollowBodies>())
        .AddSingleton<IEventHandler<EntityRemoved>>(provider => provider.GetRequiredService<FollowBodies>())
        .AddSingleton<IWeather, SteadyBreeze>()
        .AddSingleton<Harbour>()
        .AddSingleton<TakeHelm>()
        .AddSingleton<IEventHandler<PlaceOccupied>>(provider => provider.GetRequiredService<TakeHelm>())
        .AddSingleton<IEventHandler<PlaceVacated>>(provider => provider.GetRequiredService<TakeHelm>())
        .AddSingleton<IEventHandler<ComponentUpdateReceived>, SteerShip>()
        .AddSingleton<IEventHandler<EntityUsed>, TurnSail>()
        .AddSingleton<IEventHandler<EntityUsed>, SwitchLamp>()
        .AddSingleton<IEventHandler<EntityUsed>, SoundHorn>()
        .AddSingleton<IEventHandler<EntityUsed>, RefuelGenerator>()
        // First the forces, then the movement, then what players see of it.
        .AddSingleton<IEventHandler<PhysicsDue>, FlyShips>()
        .AddSingleton<IEventHandler<PhysicsDue>, MoveBodies>()
        .AddSingleton<IEventHandler<PhysicsDue>, ShowFlight>()
        .AddSingleton<IEventHandler<ComponentUpdateReceived>, AnswerLeaveRequests>()
        .AddSingleton<IEventHandler<ComponentUpdateReceived>, AnswerPings>()
        .AddSingleton<HoldSelectedItem>()
        .AddSingleton<IEventHandler<HotBarSlotSelected>>(provider => provider.GetRequiredService<HoldSelectedItem>())
        .AddSingleton<IEventHandler<InventoryChanged>>(provider => provider.GetRequiredService<HoldSelectedItem>())
        .AddSingleton<OfferPlacing>()
        .AddSingleton<IEventHandler<HotBarSlotSelected>>(provider => provider.GetRequiredService<OfferPlacing>())
        .AddSingleton<IEventHandler<InventoryChanged>>(provider => provider.GetRequiredService<OfferPlacing>())
        .AddSingleton<IEventHandler<ComponentUpdateReceived>, PlaceItem>()
        .AddSingleton<IEventHandler<CraftingDue>, FinishCrafting>()
        .AddSingleton<IEventHandler<CharacterDeleted>>(provider => provider.GetRequiredService<PlayerInventories>())
        .AddSingleton<IEventHandler<HeartbeatDue>, SendHeartbeats>()
        .AddSingleton<IEventHandler<ClientDisconnected>, LeaveWorld>();
}
