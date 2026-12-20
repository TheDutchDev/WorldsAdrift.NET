using Microsoft.Extensions.DependencyInjection;
using WorldsAdrift.Application;
using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Crafting;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.HotBars;
using WorldsAdrift.Application.World.Inventories;
using WorldsAdrift.Application.World.Leaving;
using WorldsAdrift.Application.World.Resources;
using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Islands;
using WorldsAdrift.Domain.World.Resources;
using WorldsAdrift.Unit.Items;

namespace WorldsAdrift.Unit.World;

/// <summary>The world's use cases, with fakes around them.</summary>
internal sealed class WorldFixture
{
    public static readonly Prefab Island = new("island");
    public static readonly Prefab OwnPlayer = new("Traveller", "Player");
    public static readonly Prefab OtherPlayer = new("Traveller");

    private readonly RecordingGateway _gateway = new();

    private readonly IServiceProvider _services;

    public WorldFixture(WorldOptions options) => _services = new ServiceCollection()
        .AddLogging()
        .AddSingleton<IEventBus, InProcessEventBus>()
        .AddWorld(options, new ResourceOptions())
        .AddSingleton<IClientGateway>(_gateway)
        .AddSingleton<IComponentStore>(Components)
        .AddSingleton<IWorldEventQueue>(Queue)
        .AddSingleton<IInventoryRepository>(Inventories)
        .AddSingleton<IInventoryProtocol>(InventoryProtocol)
        .AddSingleton<ICraftingProtocol>(CraftingProtocol)
        .AddSingleton<IHotBarProtocol>(HotBarProtocol)
        .AddSingleton<ILeaveProtocol, FakeLeaveProtocol>()
        .AddSingleton<IPingProtocol, FakePingProtocol>()
        .AddSingleton<IItemCatalog, FakeItemCatalog>()
        .AddSingleton<IHeartbeat, FakeHeartbeat>()
        .AddSingleton<IReferenceData, FakeReferenceData>()
        .AddSingleton<ITreeCatalog, FakeTreeCatalog>()
        .AddSingleton<IIslandLayouts>(Layouts)
        .AddSingleton<ISalvagerProtocol>(SalvagerProtocol)
        .AddSingleton<IInteractionProtocol>(InteractionProtocol)
        .AddSingleton<ITreeProtocol>(TreeProtocol)
        .AddSingleton<IMetalDepositProtocol, FakeMetalDepositProtocol>()
        .AddSingleton<ILodgingProtocol, FakeLodgingProtocol>()
        .BuildServiceProvider();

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

    public FakeTreeProtocol TreeProtocol { get; } = new();

    private GameWorld World => _services.GetRequiredService<GameWorld>();

    public IReadOnlyList<EntityId> EntitiesOf(string prefab) =>
        [.. World.Entities.Where(entity => entity.Prefab.Name == prefab).Select(entity => entity.Id)];

    public void Enter(ClientId client, Character character)
    {
        Events.Publish(new ClientConnected(client, character));
        Events.Publish(new PrefabLoaded(client, Island));
        Events.Publish(new PrefabLoaded(client, OwnPlayer));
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
