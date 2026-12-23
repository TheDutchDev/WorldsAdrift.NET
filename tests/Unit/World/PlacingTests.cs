using System.Numerics;
using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Crafting;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Inventories;
using WorldsAdrift.Application.World.Placing;
using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.Crafting;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Islands;
using WorldsAdrift.Domain.World.Placed;
using WorldsAdrift.Unit.Items;

namespace WorldsAdrift.Unit.World;

public sealed class PlacingTests
{
    private const int Box = 100;
    private const int Iron = 101;
    private const int Fire = 102;

    private static readonly ClientId Client = new(7);
    private static readonly ClientId OtherClient = new(8);
    private static readonly WorldPosition Spot = new(1, 2, 3);
    private static readonly Schematic Lamp = new("lamp", "Lamp", "tools", TimeSpan.FromSeconds(3), new ItemProduct(new ItemStack(TestItems.Torch)),
        [new Requirement("Casing", "Metal", 30, "iron")]) { Place = CraftingPlace.Fire };

    private readonly WorldFixture _world = new(new WorldOptions());

    private Character Ayla { get; } = new(CharacterUid.New(), "Ayla");

    private EntityId Player => _world.EntitiesOf("Traveller")[0];

    private EntityId Storage => _world.EntitiesOf("StorageOnGround").Single();

    private Inventory Contents => ((IContainer)_world.Find(Storage)).Contents;

    [Fact]
    public void Selecting_a_placeable_item_lets_the_player_choose_a_place()
    {
        Enter();

        Select(4);

        Assert.Contains("update 2: 1019", _world.Drain());

        Select(6);

        Assert.Contains("update 2: 1019", _world.Drain());

        Select(7);

        Assert.DoesNotContain("update 2: 1019", _world.Drain());
    }

    [Fact]
    public void A_placed_item_leaves_the_inventory_and_stands_in_the_world()
    {
        Enter();

        Place(Box, slot: 4);

        Assert.Null(_world.PlayerInventory.Find(Box));
        Assert.Equal(Spot, _world.Find(Storage).Position);
        Assert.Equal("box", Assert.Single(_world.Placed.Saved).Item.Type.Id);
    }

    [Fact]
    public void Only_the_selected_item_can_be_placed()
    {
        Enter();
        Select(5);

        Ask(Box);

        Assert.NotNull(_world.PlayerInventory.Find(Box));
        Assert.Empty(_world.Placed.Saved);
    }

    [Fact]
    public void What_is_put_in_a_box_is_still_there_after_a_restart()
    {
        Enter();
        Place(Box, slot: 4);
        Use(Client, Storage);

        Change(inventories => inventories.Own.MoveTo(inventories.Find(Storage)!, Iron, new GridPosition(0, 0)));

        Assert.Null(_world.PlayerInventory.Find(Iron));
        Assert.Equal(50, Assert.Single(Contents.Items).Stack.Amount);

        WorldFixture restarted = new(new WorldOptions());
        restarted.Placed.Saved = _world.Placed.Saved;
        restarted.Events.Publish(new WorldStarted());

        var box = (StorageEntity)restarted.Find(restarted.EntitiesOf("StorageOnGround").Single());
        Assert.Equal(50, Assert.Single(box.Contents.Items).Stack.Amount);
    }

    [Fact]
    public void A_closed_box_is_out_of_reach()
    {
        Enter();
        Place(Box, slot: 4);
        Use(Client, Storage);
        Release(Client);
        _world.Drain();

        Change(inventories => inventories.Find(Storage) is not null);

        Assert.DoesNotContain(_world.Drain(), sent => sent.StartsWith($"update {Storage.Value}"));
    }

    [Fact]
    public void Only_one_player_at_a_time_uses_a_box()
    {
        Enter();
        Place(Box, slot: 4);
        _world.Enter(OtherClient, new Character(CharacterUid.New(), "Bo"));
        _world.Events.Publish(new PrefabLoaded(OtherClient, new Prefab("StorageOnGround")));
        var box = (IContainer)_world.Find(Storage);

        Use(Client, Storage);
        Use(OtherClient, Storage);

        Assert.Equal("Ayla", box.User!.Character.Name);

        _world.Events.Publish(new ClientDisconnected(Client));

        Assert.Null(box.User);
    }

    [Fact]
    public void Only_an_empty_box_can_be_taken_back()
    {
        Enter();
        Place(Box, slot: 4);
        var box = (StorageEntity)_world.Find(Storage);
        box.Contents.Add(new ItemStack(TestItems.Oak, 5));

        Assert.Null(box.Yield);

        box.Contents.Remove(box.Contents.Items[0].Id);

        Assert.Equal("box", box.Yield!.Type.Id);
    }

    [Fact]
    public void A_station_crafts_with_the_materials_of_its_user()
    {
        Enter();
        Place(Fire, slot: 5);
        EntityId fire = OpenFire();

        Craft(new WorkbenchRequest(fire, workbench => workbench.Select(Lamp)));
        Craft(new WorkbenchRequest(fire, workbench => workbench.AddMaterial(Iron, slot: 0)));
        Craft(new WorkbenchRequest(fire, workbench => workbench.Start()));
        Release(Client);
        _world.Events.Publish((CraftingDue)Assert.Single(_world.Queue.Delayed).Event);

        Assert.Equal(20, _world.PlayerInventory.Find(Iron)!.Stack.Amount);
        Assert.Contains(_world.PlayerInventory.Items, item => item.Stack.Type.Id == "torch");
    }

    [Fact]
    public void Materials_left_on_a_station_return_to_their_owner()
    {
        Enter();
        Place(Fire, slot: 5);
        EntityId fire = OpenFire();
        Craft(new WorkbenchRequest(fire, workbench => workbench.Select(Lamp)));
        Craft(new WorkbenchRequest(fire, workbench => workbench.AddMaterial(Iron, slot: 0)));
        Assert.Equal(20, _world.PlayerInventory.Find(Iron)!.Stack.Amount);

        Release(Client);

        Assert.Equal(50, _world.PlayerInventory.Find(Iron)!.Stack.Amount);
    }

    [Fact]
    public void Leaving_stops_the_station_and_returns_the_materials()
    {
        Enter();
        Place(Fire, slot: 5);
        EntityId fire = OpenFire();
        Craft(new WorkbenchRequest(fire, workbench => workbench.Select(Lamp)));
        Craft(new WorkbenchRequest(fire, workbench => workbench.AddMaterial(Iron, slot: 0)));
        Craft(new WorkbenchRequest(fire, workbench => workbench.Start()));

        _world.Events.Publish(new ClientDisconnected(Client));

        Assert.Equal(50, _world.Inventories.Saved[Ayla.Uid].Single(item => item.Stack.Type.Id == "iron").Stack.Amount);
    }

    [Fact]
    public void A_chest_has_loot_and_disappears_when_it_is_emptied()
    {
        _world.Layouts.Layout = IslandLayout.Empty with { Chests = [new PrefabSpot("chest", Spot, Quaternion.Identity)] };
        _world.Events.Publish(new WorldStarted());
        Enter();
        _world.Events.Publish(new PrefabLoaded(Client, new Prefab("chest")));
        EntityId id = _world.EntitiesOf("chest").Single();
        var chest = (ChestEntity)_world.Find(id);
        Assert.InRange(chest.Contents.Items.Count, 2, 4);

        Use(Client, id);
        Release(Client);
        Assert.Single(_world.EntitiesOf("chest"));

        Use(Client, id);
        Change(inventories => inventories.Find(id)!.MoveAllTo(inventories.Own));
        Release(Client);

        Assert.Empty(_world.EntitiesOf("chest"));
        _world.Events.Publish(new IslandStruck(_world.Find<IslandEntity>().First()));
        Assert.Single(_world.EntitiesOf("chest"));
    }

    private void Enter()
    {
        _world.Inventories.Saved[Ayla.Uid] =
        [
            new Item(Box, new ItemStack(TestItems.Box), new GridPosition(0, 4), HotBarSlot: 4),
            new Item(Iron, new ItemStack(TestItems.Iron, 50), new GridPosition(5, 4)),
            new Item(Fire, new ItemStack(TestItems.Campfire), new GridPosition(0, 10), HotBarSlot: 5),
        ];
        _world.Enter(Client, Ayla);
    }

    private void Select(int slot)
    {
        _world.HotBarProtocol.SelectedSlot = slot;
        _world.Update(Client, Player, PlayerComponents.Interaction);
        _world.HotBarProtocol.SelectedSlot = null;
    }

    private void Place(int item, int slot)
    {
        Select(slot);
        Ask(item);
        _world.Events.Publish(new PrefabLoaded(Client, new Prefab("StorageOnGround")));
        _world.Events.Publish(new PrefabLoaded(Client, new Prefab("FireOnGround")));
        _world.Drain();
    }

    private void Ask(int item)
    {
        _world.PlacingProtocol.Request = new PlaceRequest(item, Spot, Quaternion.Identity, Parent: null, new LocalPlace(Vector3.Zero, Quaternion.Identity));
        _world.Update(Client, Player, PlayerComponents.Placing);
    }

    private EntityId OpenFire()
    {
        EntityId fire = _world.EntitiesOf("FireOnGround").Single();
        Use(Client, fire);
        return fire;
    }

    private void Use(ClientId client, EntityId target)
    {
        _world.InteractionProtocol.Used = target;
        _world.Update(client, PlayerOf(client), PlayerComponents.Interaction);
        _world.InteractionProtocol.Used = null;
    }

    private void Release(ClientId client)
    {
        _world.InteractionProtocol.IsReleased = true;
        _world.Update(client, PlayerOf(client), PlayerComponents.Interaction);
        _world.InteractionProtocol.IsReleased = false;
    }

    private EntityId PlayerOf(ClientId client) => _world.EntitiesOf("Traveller")[client == Client ? 0 : 1];

    private void Change(InventoryChange change)
    {
        _world.InventoryProtocol.Request = change;
        _world.Update(Client, Player, PlayerComponents.InventoryRequest);
    }

    private void Craft(WorkbenchRequest request)
    {
        _world.CraftingProtocol.Request = request;
        _world.Update(Client, Player, PlayerComponents.CraftingRequest);
    }
}
