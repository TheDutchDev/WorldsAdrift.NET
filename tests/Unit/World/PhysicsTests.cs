using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Unit.World;

public sealed class PhysicsTests
{
    private static readonly ClientId Physics = new(7);
    private static readonly ClientId Player = new(8);

    private readonly WorldFixture _world = new(new WorldOptions { IslandPrefab = "island" });

    [Fact]
    public void The_physics_program_sees_the_island_and_the_players()
    {
        _world.Events.Publish(new PhysicsConnected(Physics));
        Assert.Equal(["load island"], _world.Drain());

        _world.Events.Publish(new PrefabLoaded(Physics, WorldFixture.Island));
        _world.Enter(Player, new Character(CharacterUid.New()));
        _world.Events.Publish(new PrefabLoaded(Physics, WorldFixture.OtherPlayer));

        Assert.Equal(["entity 2 Traveller, components 190602, authority "], _world.Drain());
    }

    [Fact]
    public void Players_do_not_notice_when_the_physics_program_leaves()
    {
        _world.Events.Publish(new PhysicsConnected(Physics));
        _world.Enter(Player, new Character(CharacterUid.New()));

        _world.Events.Publish(new ClientDisconnected(Physics));

        Assert.Empty(_world.Drain());
    }
}
