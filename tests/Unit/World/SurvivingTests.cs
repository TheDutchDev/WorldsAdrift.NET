using System.Numerics;
using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Moving;
using WorldsAdrift.Application.World.Surviving;
using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Islands;

namespace WorldsAdrift.Unit.World;

public sealed class SurvivingTests
{
    private static readonly ClientId Client = new(7);
    private static readonly EntityId PlayerId = new(2);
    private static readonly WorldPosition SpawnPoint = new(0, -29, 0);

    private readonly WorldFixture _world = new(new WorldOptions());

    public SurvivingTests()
    {
        _world.Layouts.Layout = IslandLayout.Empty with { Landing = new Spot(SpawnPoint, Quaternion.Identity) };
        _world.Enter(Client, new Character(CharacterUid.New()));
    }

    private PlayerEntity Player => (PlayerEntity)_world.Find(PlayerId);

    [Fact]
    public void The_client_decides_where_its_player_is()
    {
        Stand(new WorldPosition(5, -30, 2));

        Assert.Equal(new WorldPosition(5, -30, 2), Player.Position);
    }

    [Fact]
    public void A_hard_landing_hurts()
    {
        Land(60);

        Assert.Equal(Health.Full - 60, Player.Health.Points);
        Assert.Equal(["update 2: 1077"], _world.Drain());
    }

    [Fact]
    public void A_dead_player_gets_the_death_screen_once()
    {
        Land(500);
        Assert.Equal(["update 2: 1077", "update 2: 1092"], _world.Drain());

        Land(500);
        Assert.Empty(_world.Drain());
    }

    [Fact]
    public void A_dead_player_comes_back_at_the_spawn_point()
    {
        Stand(new WorldPosition(50, -30, 2));
        Land(500);
        _world.Drain();

        Ask(RevivalRequest.ReviveNearby);
        Assert.True(Player.Health.IsAlive);
        Assert.Equal(SpawnPoint, Player.Position);
        Assert.False(Player.IsActive);
        Assert.Equal(["update 2: 190001", "update 2: 190605", "update 2: 1077"], _world.Drain());

        Ask(RevivalRequest.Arrive);
        Assert.True(Player.IsActive);
        Assert.Equal(["update 2: 1092", "update 2: 190002"], _world.Drain());
    }

    [Fact]
    public void Only_the_dead_can_be_revived()
    {
        Stand(new WorldPosition(50, -30, 2));

        Ask(RevivalRequest.ReviveNearby);

        Assert.Equal(50, Player.Position.X);
        Assert.Empty(_world.Drain());
    }

    [Fact]
    public void Who_falls_off_the_island_dies_in_the_end()
    {
        Stand(new WorldPosition(400, -700, 0));
        Wait();
        Assert.True(Player.Health.IsAlive);

        Stand(new WorldPosition(400, -1100, 0));
        Wait();
        Assert.False(Player.Health.IsAlive);
    }

    /// <summary>A client can still tell where the player died when the server has already revived the player.</summary>
    [Fact]
    public void A_revived_player_does_not_fall_to_death_again()
    {
        Stand(new WorldPosition(400, -1100, 0));
        Wait();
        Ask(RevivalRequest.ReviveNearby);

        Stand(new WorldPosition(400, -1100, 0));
        Wait();
        Assert.True(Player.Health.IsAlive);

        Ask(RevivalRequest.Arrive);
        Stand(new WorldPosition(1, -29, 0));
        Assert.Equal(1, Player.Position.X);
    }

    private void Stand(WorldPosition place)
    {
        _world.MovementProtocol.Movement = new Movement(place, Rotation: null);
        _world.Update(Client, PlayerId, PlayerComponents.Movement);
    }

    private void Land(int damage)
    {
        _world.HealthProtocol.Damage = damage;
        _world.Update(Client, PlayerId, PlayerComponents.Impact);
    }

    private void Ask(RevivalRequest request)
    {
        _world.HealthProtocol.Request = request;
        _world.Update(Client, PlayerId, PlayerComponents.Revival);
    }

    private void Wait() => _world.Events.Publish(new PhysicsDue(TimeSpan.FromSeconds(0.05), DateTimeOffset.UnixEpoch));
}
