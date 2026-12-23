using System.Numerics;
using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Surviving;
using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Islands;

namespace WorldsAdrift.Unit.World;

public sealed class TravellingTests
{
    private static readonly ClientId Client = new(7);
    private static readonly WorldPosition FarAway = new(5000, 0, 0);
    private static readonly WorldPosition FurtherAway = new(9000, 0, 0);

    private readonly FakeWorldAtlas _atlas = new();
    private readonly Character _character = new(CharacterUid.New());

    public TravellingTests()
    {
        _atlas.Islands.Add(FakeWorldAtlas.IslandAt("second", FarAway) with { HasRevivalChamber = true });
        _atlas.Islands.Add(FakeWorldAtlas.IslandAt("third", FurtherAway) with { HasRevivalChamber = true });
    }

    [Fact]
    public void An_island_appears_when_a_player_comes_near_and_disappears_again()
    {
        WorldFixture world = Enter();

        Move(world, FarAway);
        Assert.Contains("load second@Island", world.Drain());
        world.Events.Publish(new PrefabLoaded(Client, new Prefab("second@Island")));
        Assert.Contains(world.Drain(), sent => sent.StartsWith("entity 2 second@Island", StringComparison.Ordinal));

        Move(world, WorldPosition.Origin);
        Assert.Contains("remove 2", world.Drain());
    }

    [Fact]
    public void An_island_is_filled_once_when_the_first_player_comes_near()
    {
        WorldFixture world = Enter(fixture => fixture.Layouts.Layout =
            new IslandLayout([], [], [], [], [new PrefabSpot("DataBank_001", new WorldPosition(1, 2, 3), Quaternion.Identity)]));
        Assert.Empty(DatabanksAt(world, FarAway));

        Move(world, FarAway);
        Move(world, WorldPosition.Origin);
        Move(world, FarAway);

        Assert.Equal(new WorldPosition(5001, 2, 3), Assert.Single(DatabanksAt(world, FarAway)).Position);
    }

    [Fact]
    public void The_dead_come_back_in_the_nearest_revival_chamber()
    {
        WorldFixture world = Enter(WithChambers);

        Die(world, new WorldPosition(3000, 0, 0), RevivalRequest.ReviveNearby);

        Assert.Equal(FarAway.X, PlayerIn(world).Position.X);
        Assert.Contains(world.Find<RevivalChamberEntity>(), chamber => chamber.Position == FarAway);
    }

    [Fact]
    public void The_dead_can_choose_another_island()
    {
        WorldFixture world = Enter(WithChambers);

        Die(world, new WorldPosition(3000, 0, 0), RevivalRequest.ReviveElsewhere);

        Assert.Equal(FurtherAway.X, PlayerIn(world).Position.X);
    }

    [Fact]
    public void Players_come_back_where_they_left()
    {
        WorldFixture world = Enter(fixture => fixture.Physics.IsEverythingBlocked = true);
        Move(world, new WorldPosition(4900, 10, 0));
        world.Events.Publish(new ClientDisconnected(Client));
        Assert.Equal(new WorldPosition(4900, 10, 0), world.Whereabouts.Saved[_character.Uid].Position);

        world.Events.Publish(new ClientConnected(Client, _character));

        Assert.Equal(new WorldPosition(4900, 10, 0), PlayerIn(world).Position);
    }

    [Fact]
    public void Who_left_in_mid_air_comes_back_in_a_revival_chamber()
    {
        WorldFixture world = Create(WithChambers);
        world.Whereabouts.Saved[_character.Uid] = new Whereabouts(new WorldPosition(4000, 500, 0), HasLeftHaven: true);

        world.Enter(Client, _character);

        Assert.Equal(FarAway.X, PlayerIn(world).Position.X);
    }

    [Fact]
    public void New_players_begin_in_the_wreck_and_leave_with_the_teleporter()
    {
        _atlas.Islands[0] = _atlas.Islands[0] with { IsHaven = true };
        WorldFixture world = Enter(WithChambers);
        PlayerEntity player = PlayerIn(world);
        Assert.False(player.HasLeftHaven);
        Assert.Equal(Assert.Single(world.Find<WreckEntity>()).Inside, player.Position);

        Die(world, new WorldPosition(3000, 0, 0), RevivalRequest.ReviveNearby);
        Assert.Equal(Assert.Single(world.Find<WreckEntity>()).Inside, player.Position);

        Stand(world, Assert.Single(world.Find<HavenTeleporterEntity>()).Position);
        Wait(world, seconds: 11);
        Assert.False(player.HasLeftHaven);
        Wait(world, seconds: 1);

        Assert.True(player.HasLeftHaven);
        Assert.Contains(player.Position.X, new[] { FarAway.X, FurtherAway.X });
    }

    [Fact]
    public void The_teleporter_leaves_without_those_who_step_out()
    {
        _atlas.Islands[0] = _atlas.Islands[0] with { IsHaven = true };
        WorldFixture world = Enter(WithChambers);
        Stand(world, Assert.Single(world.Find<HavenTeleporterEntity>()).Position);
        Wait(world, seconds: 5);

        Stand(world, WorldPosition.Origin);
        Wait(world, seconds: 10);

        Assert.False(PlayerIn(world).HasLeftHaven);
    }

    private static void WithChambers(WorldFixture world) =>
        world.Layouts.Layout = IslandLayout.Empty with { RevivalChamber = Spot.Origin };

    private static PlayerEntity PlayerIn(WorldFixture world) => world.Find<PlayerEntity>().Single();

    private static IEnumerable<DatabankEntity> DatabanksAt(WorldFixture world, WorldPosition island) =>
        world.Find<DatabankEntity>().Where(databank => databank.Island.Position == island);

    private static void Move(WorldFixture world, WorldPosition position)
    {
        Stand(world, position);
        Wait(world, seconds: 1);
    }

    private static void Stand(WorldFixture world, WorldPosition position) =>
        PlayerIn(world).MoveTo(position, Quaternion.Identity, TimeSpan.Zero);

    private static void Wait(WorldFixture world, int seconds)
    {
        foreach (int _ in Enumerable.Range(0, seconds))
        {
            world.Events.Publish(new PhysicsDue(TimeSpan.FromSeconds(1), DateTimeOffset.UnixEpoch));
        }
    }

    private static void Die(WorldFixture world, WorldPosition position, RevivalRequest request)
    {
        EntityId player = PlayerIn(world).Id;
        Stand(world, position);
        world.HealthProtocol.Damage = 500;
        world.Update(Client, player, PlayerComponents.Impact);
        world.HealthProtocol.Request = request;
        world.Update(Client, player, PlayerComponents.Revival);
    }

    private WorldFixture Create(Action<WorldFixture>? prepare = null)
    {
        WorldFixture world = new(new WorldOptions(), atlas: _atlas);
        prepare?.Invoke(world);
        world.Events.Publish(new WorldStarted());
        return world;
    }

    private WorldFixture Enter(Action<WorldFixture>? prepare = null)
    {
        WorldFixture world = Create(prepare);
        world.Enter(Client, _character);
        return world;
    }
}
