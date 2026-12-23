using System.Numerics;
using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Placing;
using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Islands;
using WorldsAdrift.Domain.World.Mounted;
using WorldsAdrift.Unit.Items;

namespace WorldsAdrift.Unit.World;

public sealed class TreasureTests
{
    private const int Compass = 100;
    private const int Slot = 4;

    private static readonly ClientId Client = new(7);
    private static readonly WorldPosition Buried = new(10, 5, 0);
    private static readonly WorldPosition Elsewhere = new(25, 5, 0);

    private readonly WorldFixture _world = new(new WorldOptions());

    public TreasureTests()
    {
        _world.Layouts.Layout = IslandLayout.Empty with { Treasure = new Spot(Buried, Quaternion.Identity) };
        _world.Events.Publish(new WorldStarted());
        Character ayla = new(CharacterUid.New(), "Ayla");
        _world.Inventories.Saved[ayla.Uid] = [CompassTo(Home)];
        _world.Enter(Client, ayla);
    }

    private IslandEntity Home => _world.Find<IslandEntity>().First();

    private PlayerEntity Player => _world.SessionOf(Client).Player;

    [Fact]
    public void A_compass_points_to_the_treasure_and_can_be_taken_along()
    {
        PutDown(Elsewhere);

        CompassEntity compass = Assert.Single(_world.Find<CompassEntity>());
        Assert.Equal(Buried, compass.Target);
        Assert.Empty(_world.PlayerInventory.Items);

        Use(compass);

        Assert.Empty(_world.Find<CompassEntity>());
        Assert.Equal(Home.Island.Id, Assert.Single(_world.PlayerInventory.Items).Stack.Treasure);
    }

    [Fact]
    public void A_new_compass_gets_a_goal_when_it_is_put_down()
    {
        Player.Inventory.Take(Compass, 1);
        Player.Inventory.Add(new ItemStack(TestItems.Compass));
        int item = Player.Inventory.Items.Single().Id;
        Player.Inventory.AssignToHotBar(item, Slot);

        PutDown(Elsewhere, item);

        Assert.NotNull(Assert.Single(_world.Find<CompassEntity>()).Contents.Treasure);
    }

    [Fact]
    public void In_the_right_place_the_compass_becomes_a_chest_that_is_gone_once_it_is_empty()
    {
        PutDown(Buried + new Vector3(3, 0, 0));

        Assert.Empty(_world.Find<CompassEntity>());
        TreasureEntity treasure = Assert.Single(_world.Find<TreasureEntity>());
        Assert.False(treasure.Contents.IsEmpty);

        Use(treasure);
        Assert.Equal(treasure, Player.Using);
        foreach (Item item in treasure.Contents.Items.ToArray())
        {
            treasure.Contents.Take(item.Id, item.Stack.Amount);
        }

        _world.InteractionProtocol.IsReleased = true;
        _world.Update(Client, Player.Id, PlayerComponents.Interaction);
        _world.Queue.RunAll<TreasureLost>(_world.Events);

        Assert.Empty(_world.Find<TreasureEntity>());
    }

    private static Item CompassTo(IslandEntity island) =>
        new(Compass, new ItemStack(TestItems.Compass) { Treasure = island.Island.Id }, new GridPosition(0, 0), HotBarSlot: Slot);

    private void Use(WorldEntity entity)
    {
        _world.Events.Publish(new PrefabLoaded(Client, entity.Prefab));
        _world.InteractionProtocol.Used = entity.Id;
        _world.Update(Client, Player.Id, PlayerComponents.Interaction);
        _world.InteractionProtocol.Used = null;
    }

    private void PutDown(WorldPosition position, int item = Compass)
    {
        _world.HotBarProtocol.SelectedSlot = Slot;
        _world.Update(Client, Player.Id, PlayerComponents.Interaction);
        _world.HotBarProtocol.SelectedSlot = null;
        _world.PlacingProtocol.Request = new PlaceRequest(
            item, position, Quaternion.Identity, Parent: null, new LocalPlace(Vector3.Zero, Quaternion.Identity));
        _world.Update(Client, Player.Id, PlayerComponents.Placing);
    }
}
