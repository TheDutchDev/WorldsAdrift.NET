using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Unit.Items;

namespace WorldsAdrift.Unit.World;

public sealed class HotBarTests
{
    private const int TorchId = 100;
    private const int TorchSlot = 5;
    private static readonly ClientId Client = new(7);
    private static readonly EntityId Player = new(2);
    private static readonly Prefab TorchInHand = new("TorchInHand");

    private readonly WorldFixture _world = new(new WorldOptions { IslandPrefab = "island" });

    public HotBarTests()
    {
        Character character = new(CharacterUid.New());
        _world.Inventories.Saved[character.Uid] =
            [new Item(TorchId, new ItemStack(TestItems.Torch), new GridPosition(0, 0), TorchSlot)];
        _world.Enter(Client, character);
    }

    [Fact]
    public void The_selected_item_appears_in_the_hand()
    {
        Select(TorchSlot);
        Assert.Equal(["load TorchInHand", "update 2: 1212"], _world.Drain());

        _world.Events.Publish(new PrefabLoaded(Client, TorchInHand));
        Assert.Equal(["entity 3 TorchInHand, components 190602, authority "], _world.Drain());
    }

    [Fact]
    public void Selecting_another_slot_puts_the_item_away()
    {
        TakeTorch();

        Select(0);

        Assert.Equal(["remove 3", "update 2: 1212"], _world.Drain());
    }

    [Fact]
    public void Selecting_the_same_slot_again_changes_nothing()
    {
        TakeTorch();

        Select(TorchSlot);

        Assert.Empty(_world.Drain());
    }

    [Fact]
    public void An_item_that_is_thrown_away_leaves_the_hand()
    {
        TakeTorch();
        _world.InventoryProtocol.Request = inventories => inventories.Own.Remove(TorchId);

        _world.Update(Client, Player, PlayerComponents.InventoryRequest);

        Assert.Equal(["update 2: 1081", "remove 3", "update 2: 1212"], _world.Drain());
    }

    [Fact]
    public void An_item_put_in_the_selected_slot_appears_at_once()
    {
        Select(TorchSlot + 1);
        _world.InventoryProtocol.Request = inventories => inventories.Own.AssignToHotBar(TorchId, TorchSlot + 1);

        _world.Update(Client, Player, PlayerComponents.InventoryRequest);

        Assert.Equal(["update 2: 1081", "load TorchInHand", "update 2: 1212"], _world.Drain());
    }

    [Fact]
    public void Leaving_takes_the_item_along()
    {
        TakeTorch();
        ClientId other = new(8);
        _world.Enter(other, new Character(CharacterUid.New()));
        _world.Events.Publish(new PrefabLoaded(other, WorldFixture.OtherPlayer));
        _world.Events.Publish(new PrefabLoaded(other, TorchInHand));
        _world.Drain();

        _world.Events.Publish(new ClientDisconnected(Client));

        Assert.Equal(["remove 3", "remove 2"], _world.Drain());
    }

    private void TakeTorch()
    {
        Select(TorchSlot);
        _world.Events.Publish(new PrefabLoaded(Client, TorchInHand));
        _world.Drain();
    }

    private void Select(int slot)
    {
        _world.HotBarProtocol.SelectedSlot = slot;
        _world.Update(Client, Player, PlayerComponents.Interaction);
        _world.HotBarProtocol.SelectedSlot = null;
    }
}
