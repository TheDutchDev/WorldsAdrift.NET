using System.Numerics;
using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Resources;
using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Islands;
using WorldsAdrift.Domain.World.Physics;

namespace WorldsAdrift.Unit.World;

public sealed class MovingTests
{
    private static readonly ClientId Client = new(7);
    private static readonly WorldPosition Below = new(0, -5, 0);

    private readonly WorldFixture _world = new(new WorldOptions { IslandPrefab = "island" });

    [Fact]
    public void What_falls_is_shown_where_it_is()
    {
        EntityId pod = ShootPod();
        _world.Physics.Moved[pod] = new BodyMotion(Below, Quaternion.Identity, Vector3.Zero, Vector3.Zero, IsAtRest: false);

        _world.Events.Publish(new PhysicsDue(TimeSpan.FromSeconds(0.05), DateTimeOffset.UnixEpoch));

        Assert.Equal([$"update {pod.Value}: {FakeMotionProtocol.Transform.Value}"], _world.Drain());
        WorldEntity entity = _world.Find(pod);
        Assert.Equal((Below, 0.05), (entity.Position, entity.SecondsMoved));
    }

    [Fact]
    public void What_is_gone_does_not_fall_any_further()
    {
        EntityId pod = ShootPod();
        Assert.Contains(pod, _world.Physics.Falling.Keys);

        _world.Events.Publish(new DebrisDue(_world.Find(pod)));

        Assert.DoesNotContain(pod, _world.Physics.Falling.Keys);
    }

    private EntityId ShootPod()
    {
        _world.Layouts.Layout = new IslandLayout([], [], [new Spot(WorldPosition.Origin, Quaternion.Identity)], [], []);
        _world.Events.Publish(new WorldStarted());
        _world.Enter(Client, new Character(CharacterUid.New()));
        _world.Events.Publish(new PrefabLoaded(Client, new Prefab("EggHolder")));
        _world.Events.Publish(new PrefabLoaded(Client, new Prefab("Egg")));
        EntityId pod = _world.EntitiesOf("Egg").Single();
        _world.SalvagerProtocol.Shots.Add(new SalvagerShot(pod, WorldPosition.Origin));
        _world.Update(Client, _world.EntitiesOf("Traveller").Single(), PlayerComponents.Salvager);
        _world.Drain();
        return pod;
    }
}
