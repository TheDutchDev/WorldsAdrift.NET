using System.Numerics;
using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Islands;
using WorldsAdrift.Domain.World.Placed;
using WorldsAdrift.Domain.World.Projectiles;
using WorldsAdrift.Domain.World.Turrets;
using WorldsAdrift.Unit.Items;

namespace WorldsAdrift.Unit.World;

public sealed class TurretTests
{
    private static readonly ClientId Client = new(7);
    private static readonly TimeSpan Tick = TimeSpan.FromMilliseconds(100);
    private static readonly WorldPosition There = new(100, 5, 100);

    private readonly WorldFixture _world = new(new WorldOptions());

    private TurretEntity Turret => _world.Find<TurretEntity>().Single();

    private PlayerEntity Player => _world.SessionOf(Client).Player;

    [Fact]
    public void A_turret_wakes_up_and_shoots_at_who_comes_close()
    {
        Start();
        Watch(seconds: 1);
        Assert.Equal(TurretMood.Asleep, Turret.Mood);

        WorldPosition spot = There + new Vector3(20, 0, 0);
        MovePlayer(spot);
        Watch(seconds: 1);
        _world.Queue.RunAll<TurretShotDue>(_world.Events);

        Assert.Equal(TurretMood.Attacking, Turret.Mood);
        ProjectileEntity[] projectiles = [.. _world.Find<ProjectileEntity>()];
        Assert.Equal(3, projectiles.Length);
        Vector3 toPlayer = Vector3.Normalize(spot + new Vector3(0, 1, 0) - projectiles[0].Shot.Muzzle);
        Assert.True(Vector3.Dot(Vector3.Normalize(projectiles[0].Shot.Velocity), toPlayer) > 0.99f);
    }

    [Fact]
    public void A_projectile_hurts_the_player()
    {
        Start();
        MovePlayer(There + new Vector3(8, 0, 0));
        Watch(seconds: 1);
        _world.Queue.RunAll<TurretShotDue>(_world.Events);

        Watch(seconds: 1);

        Assert.True(Player.Health.Points < Health.Full);
    }

    [Fact]
    public void A_turret_sees_nobody_behind_a_wall()
    {
        Start();
        _world.Physics.IsEverythingBlocked = true;
        MovePlayer(There + new Vector3(10, 0, 0));

        Watch(seconds: 2);

        Assert.Equal(TurretMood.Asleep, Turret.Mood);
    }

    [Fact]
    public void A_turret_gives_up_after_a_while()
    {
        Start();
        MovePlayer(There + new Vector3(10, 0, 0));
        Watch(seconds: 1);
        MovePlayer(There + new Vector3(90, 0, 0));

        Watch(seconds: 1);
        Assert.Equal(TurretMood.Guessing, Turret.Mood);
        Watch(seconds: 6);
        Assert.Equal(TurretMood.Alert, Turret.Mood);
        Watch(seconds: 8);
        Assert.Equal(TurretMood.Asleep, Turret.Mood);
    }

    [Fact]
    public void A_broken_turret_is_quiet_until_it_is_rebuilt()
    {
        Start();
        MovePlayer(There + new Vector3(10, 0, 0));
        _world.Events.Publish(new BulletHit(
            _world.SessionOf(Client), Turret, new(Turret.Id, new LocalPlace(Vector3.Zero, Quaternion.Identity), DamageMultiplier: 1), Damage: 100));

        Watch(seconds: 2);
        Assert.Equal(TurretMood.Broken, Turret.Mood);

        _world.Events.Publish(new IslandStruck(_world.Find<IslandEntity>().First()));
        Watch(seconds: 1);
        Assert.Equal(TurretMood.Attacking, Turret.Mood);
        Assert.Equal(0, Turret.Condition.Damage);
    }

    [Fact]
    public void No_turret_stands_where_players_have_built()
    {
        _world.Placed.Saved = [new PlacedItem(new ItemStack(TestItems.Box), There + new Vector3(20, 0, 0), Quaternion.Identity, Contents: [])];

        Start();

        Assert.Empty(_world.Find<TurretEntity>());
    }

    private void Start()
    {
        _world.Layouts.Layout = IslandLayout.Empty with { Turrets = [new PrefabSpot("LightTurret", There, Quaternion.Identity)] };
        _world.Events.Publish(new WorldStarted());
        _world.Enter(Client, new Character(CharacterUid.New(), "Ayla"));
        _world.Events.Publish(new PrefabLoaded(Client, new Prefab("LightTurret")));
        _world.Update(Client, Player.Id, PlayerComponents.LoadingResponse);
        MovePlayer(WorldPosition.Origin);
    }

    private void MovePlayer(WorldPosition position) => Player.MoveTo(position, Quaternion.Identity, TimeSpan.Zero);

    private void Watch(double seconds)
    {
        for (int i = 0; i < seconds * 10 + 1; i++)
        {
            _world.Clock.Advance(Tick);
            _world.Events.Publish(new PhysicsDue(Tick, _world.Clock.GetUtcNow()));
        }
    }
}
