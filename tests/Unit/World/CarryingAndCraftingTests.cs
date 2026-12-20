using WorldsAdrift.Application.Characters;
using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Crafting;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Inventories;
using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.Crafting;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Unit.Items;

namespace WorldsAdrift.Unit.World;

public sealed class CarryingAndCraftingTests
{
    private const int Iron = 100;

    private static readonly ClientId Client = new(7);
    private static readonly EntityId Player = new(2);
    private static readonly Character Ayla = new(CharacterUid.New(), "Ayla");
    private static readonly Schematic Lamp = new("lamp", "Lamp", "tools", TimeSpan.FromSeconds(3), new ItemProduct(new ItemStack(TestItems.Torch)),
        [new Requirement("Casing", "Metal", 30, "iron")]);

    private readonly WorldFixture _world = new(new WorldOptions
    {
        IslandPrefab = "island",
        StartingItems = new Dictionary<string, int> { ["iron"] = 50 },
    });

    public CarryingAndCraftingTests() => _world.Enter(Client, Ayla);

    [Fact]
    public void A_carried_out_request_is_saved_and_answered()
    {
        AskInventory(inventories => inventories.Own.Move(Iron, new GridPosition(5, 5)));

        Assert.Equal(["update 2: 1081"], _world.Drain());
        Assert.Equal(new GridPosition(5, 5), Assert.Single(Saved).Position);
    }

    [Fact]
    public void A_refused_request_is_answered_too_because_the_client_waits_for_it()
    {
        AskInventory(inventories => inventories.Own.Move(Iron, new GridPosition(-1, 0)));

        Assert.Equal(["update 2: 1081"], _world.Drain());
        Assert.Empty(_world.Inventories.Saved);
    }

    [Fact]
    public void Crafting_takes_the_time_of_the_schematic()
    {
        FillWorkbench();

        AskWorkbench(workbench => workbench.Start());

        Assert.Equal(["update 2: 2", "update 2: 1", "update 2: 1081"], _world.Drain());
        (TimeSpan delay, object due) = Assert.Single(_world.Queue.Delayed);
        Assert.Equal(Lamp.TimeToCraft, delay);

        _world.Events.Publish((CraftingDue)due);

        Assert.Equal(["update 2: 1", "update 2: 3", "update 2: 1081"], _world.Drain());
        Assert.Equal([("iron", 20), ("torch", 1)], Saved.Select(item => (item.Stack.Type.Id, item.Stack.Amount)));
    }

    [Fact]
    public void Starting_twice_crafts_once()
    {
        FillWorkbench();

        AskWorkbench(workbench => workbench.Start());
        AskWorkbench(workbench => workbench.Start());

        Assert.Single(_world.Queue.Delayed);
    }

    [Fact]
    public void Materials_on_the_workbench_are_never_lost()
    {
        FillWorkbench();
        Assert.DoesNotContain(_world.Inventories.Saved.Values, items => items.Sum(item => item.Stack.Amount) < 50);
        AskWorkbench(workbench => workbench.Start());

        _world.Events.Publish(new ClientDisconnected(Client));

        Assert.Equal(50, Assert.Single(Saved).Stack.Amount);
        _world.Drain();
        _world.Events.Publish((CraftingDue)Assert.Single(_world.Queue.Delayed).Event);
        Assert.Empty(_world.Drain());
    }

    [Fact]
    public void A_deleted_character_leaves_no_inventory_behind()
    {
        _world.Events.Publish(new ClientDisconnected(Client));
        Assert.NotEmpty(_world.Inventories.Saved);

        _world.Events.Publish(new CharacterDeleted(Ayla.Uid));

        Assert.Empty(_world.Inventories.Saved);
    }

    private IReadOnlyList<Item> Saved => _world.Inventories.Saved[Ayla.Uid];

    private void FillWorkbench()
    {
        AskWorkbench(workbench => workbench.Select(Lamp));
        AskWorkbench(workbench => workbench.AddMaterial(Iron, slot: 0));
        _world.Drain();
    }

    private void AskInventory(InventoryChange change)
    {
        _world.InventoryProtocol.Request = change;
        _world.Update(Client, Player, PlayerComponents.InventoryRequest);
    }

    private void AskWorkbench(WorkbenchChange change)
    {
        _world.CraftingProtocol.Request = new WorkbenchRequest(Place: null, change);
        _world.Update(Client, Player, PlayerComponents.CraftingRequest);
    }
}
