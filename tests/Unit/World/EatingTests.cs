using WorldsAdrift.Application.World;
using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Unit.Items;

namespace WorldsAdrift.Unit.World;

public sealed class EatingTests
{
    private const int FoodSlot = 4;

    private static readonly ClientId Client = new(7);

    private readonly WorldFixture _world = new(new WorldOptions { IslandPrefab = "island", SpawnPoint = WorldPosition.Origin });
    private readonly PlayerEntity _player;

    public EatingTests()
    {
        _world.Enter(Client, new Character(CharacterUid.New()));
        _player = _world.Find<PlayerEntity>().Single();
        _player.Inventory.Add(new ItemStack(TestItems.Steak, 2));
        _player.Inventory.AssignToHotBar(_player.Inventory.Items[0].Id, FoodSlot);
        _world.HotBarProtocol.SelectedSlot = FoodSlot;
        _world.Update(Client, _player.Id, PlayerComponents.Interaction);
        _player.Health.Harm(100);
    }

    [Fact]
    public void Eating_gives_health_and_uses_up_the_food()
    {
        Eat();
        Assert.Equal((140, 1), (_player.Health.Points, _player.Inventory.Count("steak")));

        Eat();
        Assert.Equal((180, 0), (_player.Health.Points, _player.Inventory.Count("steak")));
        Assert.Null(_player.Held);
    }

    [Fact]
    public void Nobody_gets_healthier_than_healthy()
    {
        _player.Health.Gain(90);

        Eat();

        Assert.Equal(Health.Full, _player.Health.Points);
    }

    private void Eat() => _world.Update(Client, _player.Held!.Id, HeldItemComponents.Eating);
}
