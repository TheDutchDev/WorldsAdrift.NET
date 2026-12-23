using Microsoft.Extensions.DependencyInjection;
using WorldsAdrift.Application;
using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.Social;
using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Chatting;
using WorldsAdrift.Application.World.Conquering;
using WorldsAdrift.Application.World.Crafting;
using WorldsAdrift.Application.World.Creatures;
using WorldsAdrift.Application.World.Damaging;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Flying;
using WorldsAdrift.Application.World.HotBars;
using WorldsAdrift.Application.World.Inventories;
using WorldsAdrift.Application.World.Islands;
using WorldsAdrift.Application.World.Knowing;
using WorldsAdrift.Application.World.Leaving;
using WorldsAdrift.Application.World.Moving;
using WorldsAdrift.Application.World.Physics;
using WorldsAdrift.Application.World.Placing;
using WorldsAdrift.Application.World.Questing;
using WorldsAdrift.Application.World.Resources;
using WorldsAdrift.Application.World.Scanning;
using WorldsAdrift.Application.World.Shipbuilding;
using WorldsAdrift.Application.World.Shooting;
using WorldsAdrift.Application.World.Socialising;
using WorldsAdrift.Application.World.Surviving;
using WorldsAdrift.Application.World.Travelling;
using WorldsAdrift.Application.World.Weather;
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
using WorldsAdrift.Unit.Items;

namespace WorldsAdrift.Unit.World;

/// <summary>The world's use cases, with fakes around them.</summary>
internal sealed class WorldFixture
{
    public static readonly Prefab Island = new("island@Island");
    public static readonly Prefab OwnPlayer = new("Traveller", "Player");
    public static readonly Prefab OtherPlayer = new("Traveller");

    private readonly RecordingGateway _gateway = new();

    private readonly IServiceProvider _services;

    /// <param name="options">How the world is set up.</param>
    /// <param name="knowledge">What was stored by a server that ran before this one.</param>
    /// <param name="atlas">The map, when one island is not enough.</param>
    public WorldFixture(WorldOptions options, FakeKnowledgeRepository? knowledge = null, FakeWorldAtlas? atlas = null)
    {
        Knowledge = knowledge ?? new FakeKnowledgeRepository();
        _services = new ServiceCollection()
            .AddLogging()
            .AddSingleton<IEventBus, InProcessEventBus>()
            .AddWorld(options, new ResourceOptions(), new CreatureOptions())
            .AddSingleton<IClientGateway>(_gateway)
            .AddSingleton<IComponentStore>(Components)
            .AddSingleton<IWorldEventQueue>(Queue)
            .AddSingleton<IInventoryRepository>(Inventories)
            .AddSingleton<IInventoryProtocol>(InventoryProtocol)
            .AddSingleton<ICraftingProtocol>(CraftingProtocol)
            .AddSingleton<IHotBarProtocol>(HotBarProtocol)
            .AddSingleton<ILeaveProtocol, FakeLeaveProtocol>()
            .AddSingleton<ILoadingProtocol>(LoadingProtocol)
            .AddSingleton<IPingProtocol, FakePingProtocol>()
            .AddSingleton<IItemCatalog, FakeItemCatalog>()
            .AddSingleton<IHeartbeat, FakeHeartbeat>()
            .AddSingleton<IReferenceData, FakeReferenceData>()
            .AddSingleton<ITreeCatalog, FakeTreeCatalog>()
            .AddSingleton<IWorldAtlas>(atlas ?? new FakeWorldAtlas())
            .AddSingleton<IIslandTerrain, FakeIslandTerrain>()
            .AddSingleton<IIslandLayouts>(Layouts)
            .AddSingleton<IIslandProtocol, FakeIslandProtocol>()
            .AddSingleton<IHavenProtocol, FakeHavenProtocol>()
            .AddSingleton<IWhereaboutsRepository>(Whereabouts)
            .AddSingleton<ISalvagerProtocol>(SalvagerProtocol)
            .AddSingleton<IInteractionProtocol>(InteractionProtocol)
            .AddSingleton<ITreeProtocol, FakeTreeProtocol>()
            .AddSingleton<IMetalDepositProtocol, FakeMetalDepositProtocol>()
            .AddSingleton<ILodgingProtocol, FakeLodgingProtocol>()
            .AddSingleton<IRockCatalog, FakeRockCatalog>()
            .AddSingleton<IBodyCatalog, FakeBodyCatalog>()
            .AddSingleton<IPhysicsEngine>(Physics)
            .AddSingleton<IHandlingProtocol>(HandlingProtocol)
            .AddSingleton<IGearProtocol>(GearProtocol)
            .AddSingleton<IMotionProtocol, FakeMotionProtocol>()
            .AddSingleton<IScannerProtocol>(ScannerProtocol)
            .AddSingleton<IPlacingProtocol>(PlacingProtocol)
            .AddSingleton<IPlacedItemRepository>(Placed)
            .AddSingleton<ITowerProtocol>(TowerProtocol)
            .AddSingleton<ILootCatalog, FakeLootCatalog>()
            .AddSingleton<ILoreLibrary, FakeLoreLibrary>()
            .AddSingleton<ILoreProtocol>(LoreProtocol)
            .AddSingleton(new Random(1))
            .AddSingleton<IKnowledgeRepository>(Knowledge)
            .AddSingleton<IKnowledgeProtocol>(KnowledgeProtocol)
            .AddSingleton<IKnowledgeTree, FakeKnowledgeTree>()
            .AddSingleton<IShipPartCatalog, FakeShipPartCatalog>()
            .AddSingleton<ISchematicCatalog, FakeSchematicCatalog>()
            .AddSingleton<IDesignCatalog, FakeDesignCatalog>()
            .AddSingleton<IHullCatalog, FakeHullCatalog>()
            .AddSingleton<IHullDesignRepository>(HullDesigns)
            .AddSingleton<IShipRepository>(Ships)
            .AddSingleton<IShipyardProtocol>(ShipyardProtocol)
            .AddSingleton<IBlueprintProtocol>(BlueprintProtocol)
            .AddSingleton<IBlueprintRepository, FakeBlueprintRepository>()
            .AddSingleton<IShipProtocol, FakeShipProtocol>()
            .AddSingleton<IConditionProtocol, FakeConditionProtocol>()
            .AddSingleton<IReviverProtocol, FakeReviverProtocol>()
            .AddSingleton<IBagRepository>(Bags)
            .AddSingleton<ILiftToolProtocol>(LiftToolProtocol)
            .AddSingleton<IFlightProtocol>(FlightProtocol)
            .AddSingleton<IShipDeviceProtocol, FakeShipDeviceProtocol>()
            .AddSingleton<IMovementProtocol>(MovementProtocol)
            .AddSingleton<IHealthProtocol>(HealthProtocol)
            .AddSingleton<IChatProtocol>(ChatProtocol)
            .AddSingleton<IQuestRepository>(Quests)
            .AddSingleton<IQuestProtocol>(QuestProtocol)
            .AddSingleton<INoteRepository, FakeNoteRepository>()
            .AddSingleton<INoteProtocol>(NoteProtocol)
            .AddSingleton<ISocialProtocol>(SocialProtocol)
            .AddSingleton<ISocialRepository, FakeSocialRepository>()
            .AddSingleton<SocialService>()
            .AddSingleton<IClockProtocol, FakeClockProtocol>()
            .AddSingleton<IMealProtocol, FakeMealProtocol>()
            .AddSingleton<IFirearmProtocol>(FirearmProtocol)
            .AddSingleton<IGunProtocol>(GunProtocol)
            .AddSingleton<ITurretCatalog, FakeTurretCatalog>()
            .AddSingleton<ITurretProtocol, FakeTurretProtocol>()
            .AddSingleton<ISpeciesCatalog>(SpeciesCatalog)
            .AddSingleton<ICreatureProtocol, FakeCreatureProtocol>()
            .AddSingleton<IWeatherProtocol, FakeWeatherProtocol>()
            .AddSingleton<TimeProvider>(Clock)
        .BuildServiceProvider();
    }

    public IEventBus Events => _services.GetRequiredService<IEventBus>();

    /// <summary>What the only player carries.</summary>
    public Inventory PlayerInventory => World.Entities.OfType<PlayerEntity>().Single().Inventory;

    public FakeComponentStore Components { get; } = new();

    public FakeEventQueue Queue { get; } = new();

    public FakeInventoryRepository Inventories { get; } = new();

    public FakeInventoryProtocol InventoryProtocol { get; } = new();

    public FakeHotBarProtocol HotBarProtocol { get; } = new();

    public FakeCraftingProtocol CraftingProtocol { get; } = new();

    public FakeIslandLayouts Layouts { get; } = new();

    public FakeSalvagerProtocol SalvagerProtocol { get; } = new();

    public FakeInteractionProtocol InteractionProtocol { get; } = new();

    public FakePhysicsEngine Physics { get; } = new();

    public FakeGearProtocol GearProtocol { get; } = new();

    public FakeHandlingProtocol HandlingProtocol { get; } = new();

    public FakePlacingProtocol PlacingProtocol { get; } = new();

    public FakeTowerProtocol TowerProtocol { get; } = new();

    public FakePlacedItemRepository Placed { get; } = new();

    public FakeBagRepository Bags { get; } = new();

    public FakeScannerProtocol ScannerProtocol { get; } = new();

    public FakeKnowledgeRepository Knowledge { get; }

    public FakeLoreProtocol LoreProtocol { get; } = new();

    public FakeKnowledgeProtocol KnowledgeProtocol { get; } = new();

    public FakeHullDesignRepository HullDesigns { get; } = new();

    public FakeWhereaboutsRepository Whereabouts { get; } = new();

    public FakeShipRepository Ships { get; } = new();

    public FakeBlueprintProtocol BlueprintProtocol { get; } = new();

    public FakeShipyardProtocol ShipyardProtocol { get; } = new();

    public FakeLiftToolProtocol LiftToolProtocol { get; } = new();

    public FakeFlightProtocol FlightProtocol { get; } = new();

    public FakeMovementProtocol MovementProtocol { get; } = new();

    public FakeHealthProtocol HealthProtocol { get; } = new();

    public FakeLoadingProtocol LoadingProtocol { get; } = new();

    public FakeChatProtocol ChatProtocol { get; } = new();

    public FakeNoteProtocol NoteProtocol { get; } = new();

    public FakeSocialProtocol SocialProtocol { get; } = new();

    public SocialService Social => _services.GetRequiredService<SocialService>();

    public Shipwright Shipwright => _services.GetRequiredService<Shipwright>();

    public DamageControl DamageControl => _services.GetRequiredService<DamageControl>();

    public FakeFirearmProtocol FirearmProtocol { get; } = new();

    public FakeGunProtocol GunProtocol { get; } = new();

    public FakeQuestRepository Quests { get; } = new();

    public FakeQuestProtocol QuestProtocol { get; } = new();

    public FakeClock Clock { get; } = new();

    public FakeSpeciesCatalog SpeciesCatalog { get; } = new();

    private GameWorld World => _services.GetRequiredService<GameWorld>();

    public IReadOnlyList<EntityId> EntitiesOf(string prefab) =>
        [.. World.Entities.Where(entity => entity.Prefab.Name == prefab).Select(entity => entity.Id)];

    public WorldEntity Find(EntityId id) => World.Find(id)!;

    public IEnumerable<TEntity> Find<TEntity>() where TEntity : WorldEntity => World.Entities.OfType<TEntity>();

    public PlayerSession SessionOf(ClientId client) => _services.GetRequiredService<WorldSessions>().Find(client)!;

    public void Enter(ClientId client, Character character)
    {
        Events.Publish(new ClientConnected(client, character));
        Events.Publish(new PrefabLoaded(client, Island));
        Events.Publish(new PrefabLoaded(client, OwnPlayer));
        Components.Applied.Clear();
        Drain();
    }

    public void Update(ClientId client, EntityId entity, ComponentId component) =>
        Events.Publish(new ComponentUpdateReceived(client, entity, new ComponentPayload(component, [])));

    /// <summary>Returns what was sent since the last call.</summary>
    public IReadOnlyList<string> Drain()
    {
        List<string> sent = [.. _gateway.Sent];
        _gateway.Sent.Clear();
        return sent;
    }
}
