using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Moving;
using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Unit.Items;

namespace WorldsAdrift.Unit.World;

public sealed class BagTests
{
    private const int OnBelt = 100;
    private const int InBackpack = 101;
    private const int Worn = 102;

    private static readonly ClientId First = new(7);
    private static readonly ClientId Second = new(8);
    private static readonly WorldPosition Place = new(5, -30, 2);

    private readonly Character _ayla = new(CharacterUid.New(), "Ayla");
    private readonly Character _bram = new(CharacterUid.New(), "Bram");

    private WorldFixture _world = new(new WorldOptions());

    [Fact]
    public void The_dead_lose_what_is_in_their_backpack()
    {
        Begin();

        Die();

        Assert.Equal([OnBelt, Worn], _world.SessionOf(First).Player.Inventory.Items.Select(item => item.Id).Order());
        Item lost = Assert.Single(Bag.Contents.Items);
        Assert.Equal((TestItems.Iron, 40, new GridPosition(2, 5)), (lost.Stack.Type, lost.Stack.Amount, lost.Position));
        Assert.True((Bag.Position - Place).Length() < 1);
        Assert.Contains(Bag.Id, _world.Physics.Falling.Keys);
    }

    [Fact]
    public void Without_anything_in_the_backpack_there_is_no_bag()
    {
        Begin();
        _world.SessionOf(First).Player.Inventory.Remove(InBackpack);

        Die();

        Assert.Empty(_world.Find<BagEntity>());
    }

    [Fact]
    public void Everyone_can_open_a_bag_where_players_fight()
    {
        Begin();
        Die();

        Open(Second);

        Assert.NotNull(Bag.User);
    }

    [Fact]
    public void In_peaceful_regions_a_bag_is_for_its_owner_first()
    {
        _world = new WorldFixture(new WorldOptions { WarRules = WarRules.OnlyInTheBadlands });
        Begin();
        Die();

        Open(Second);
        Assert.Null(Bag.User);

        _world.Queue.RunAll<BagUnlocked>(_world.Events);
        Open(Second);
        Assert.NotNull(Bag.User);
    }

    [Fact]
    public void An_empty_bag_disappears()
    {
        Begin();
        Die();
        Open(Second);
        Bag.Contents.MoveAllTo(_world.SessionOf(Second).Player.Inventory);

        Open(Second);

        Assert.Empty(_world.Find<BagEntity>());
        Assert.Empty(_world.Bags.Saved);
    }

    [Fact]
    public void Bags_are_still_there_after_a_restart()
    {
        Begin();
        Die();

        WorldFixture next = new(new WorldOptions());
        next.Bags.Saved = _world.Bags.Saved;
        next.Events.Publish(new WorldStarted());

        Assert.Single(next.Find<BagEntity>().Single().Contents.Items);
    }

    private BagEntity Bag => _world.Find<BagEntity>().Single();

    private void Begin()
    {
        _world.Inventories.Saved[_ayla.Uid] =
        [
            new Item(OnBelt, new ItemStack(TestItems.Torch), new GridPosition(0, 15, IsRotated: true), HotBarSlot: 4),
            new Item(InBackpack, new ItemStack(TestItems.Iron, 40), new GridPosition(2, 5)),
            new Item(Worn, new ItemStack(TestItems.Shirt), Position: null),
        ];
        _world.Enter(First, _ayla);
        _world.Enter(Second, _bram);
        _world.Events.Publish(new PrefabLoaded(Second, new Prefab("Bag")));
        _world.MovementProtocol.Movement = new Movement(Place, Rotation: null);
        _world.Update(First, _world.SessionOf(First).Player.Id, PlayerComponents.Movement);
    }

    private void Die()
    {
        _world.HealthProtocol.Damage = 500;
        _world.Update(First, _world.SessionOf(First).Player.Id, PlayerComponents.Impact);
    }

    private void Open(ClientId client)
    {
        _world.InteractionProtocol.Used = Bag.Id;
        _world.Update(client, _world.SessionOf(client).Player.Id, PlayerComponents.Interaction);
        _world.InteractionProtocol.Used = null;
    }
}
