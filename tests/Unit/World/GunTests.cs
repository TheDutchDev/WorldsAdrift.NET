using System.Numerics;
using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Physics;
using WorldsAdrift.Application.World.Shooting;
using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.Ships;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Projectiles;
using WorldsAdrift.Domain.World.Ships;
using WorldsAdrift.Domain.World.Ships.Guns;
using WorldsAdrift.Unit.Items;
using WorldsAdrift.Unit.Ships;

namespace WorldsAdrift.Unit.World;

public sealed class GunTests
{
    private static readonly ClientId Ayla = new(7);
    private static readonly ClientId Bram = new(8);
    private static readonly FakeShipPartCatalog Parts = new();
    private static readonly LocalPlace Middle = new(Vector3.Zero, Quaternion.Identity);
    private static readonly Hull Wide = new HullDrawing().Add(0, 0, 4).ToHull();
    private static readonly WorldPosition Here = new(0, 50, 0);
    private static readonly WorldPosition There = new(0, 50, 40);

    private WorldFixture _world = null!;

    public GunTests() => Start(new WorldOptions());

    private CannonEntity Cannon => _world.Find<CannonEntity>().Single();

    private SwivelGunEntity Swivel => _world.Find<SwivelGunEntity>().Single();

    private ShipEntity Target => _world.Find<ShipEntity>().Single(ship => ship.Position == There);

    private PlayerEntity Gunner => _world.SessionOf(Ayla).Player;

    private PlayerEntity Victim => _world.SessionOf(Bram).Player;

    [Fact]
    public void The_one_behind_the_gun_aims_and_fires_it()
    {
        Use(Cannon, Purpose.Operate);
        Assert.Same(Cannon, _world.GunProtocol.Manned);

        Fire(at: There);

        Shot shot = Assert.Single(_world.Find<ProjectileEntity>()).Shot;
        Assert.Same(Gunner, shot.Shooter);
        Assert.True(shot.Velocity.Z > 50);
        Assert.Equal(19, Cannon.Contents.Items.Single().Stack.Amount);
        Assert.True(Cannon.Heat.Temperature > 0);

        Fire(at: There);
        Assert.Single(_world.Find<ProjectileEntity>());
    }

    [Fact]
    public void Looking_into_the_box_does_not_man_the_gun()
    {
        Use(Cannon, Purpose.OpenContents);

        Fire(at: There);

        Assert.Null(_world.GunProtocol.Manned);
        Assert.Empty(_world.Find<ProjectileEntity>());
    }

    [Fact]
    public void Letting_go_of_the_gun_frees_it()
    {
        Use(Cannon, Purpose.Operate);
        Use(Cannon, Purpose.Operate);

        Assert.Null(_world.GunProtocol.Manned);
        Assert.Null(Cannon.Gunner);
    }

    [Fact]
    public void A_shell_that_hits_a_ship_damages_it()
    {
        Use(Cannon, Purpose.Operate);
        Fire(at: There);
        ShipEntity target = Target;
        _world.Physics.Obstacle = new Obstacle(target.Id, There);

        LetFly();

        Assert.True(target.Condition.Damage > 0);
        Assert.Equal(0, Cannon.Attachment!.Ship.Condition.Damage);
        Assert.Same(target, Assert.Single(_world.GunProtocol.Strikes).Target);
        Assert.True(Assert.Single(_world.Find<ProjectileEntity>()).IsSpent);
    }

    [Fact]
    public void An_explosion_harms_the_players_around_it_and_nobody_else()
    {
        Victim.MoveTo(There, Quaternion.Identity, TimeSpan.Zero);
        Use(Cannon, Purpose.Operate);
        Fire(at: There);
        _world.Physics.Obstacle = new Obstacle(Entity: null, There + new Vector3(0, 1, -2));

        LetFly();

        Assert.InRange(Victim.Health.Points, 1, Health.Full - 1);
        Assert.Equal(Health.Full, Gunner.Health.Points);
    }

    [Fact]
    public void Where_there_is_a_truce_players_and_ships_are_safe()
    {
        Start(new WorldOptions { WarRules = WarRules.OnlyInTheBadlands });
        Victim.MoveTo(There, Quaternion.Identity, TimeSpan.Zero);
        Use(Cannon, Purpose.Operate);
        Fire(at: There);
        _world.Physics.Obstacle = new Obstacle(Target.Id, There);

        LetFly();

        Assert.Equal(Health.Full, Victim.Health.Points);
        Assert.Equal(0, Target.Condition.Damage);
    }

    [Fact]
    public void Pellets_harm_only_who_is_close_enough()
    {
        Use(Swivel, Purpose.Operate);
        Victim.MoveTo(There, Quaternion.Identity, TimeSpan.Zero);
        _world.GunProtocol.Shot = new PelletShot(Swivel.Id, [Hit(Victim), Hit(Victim)]);
        Victim.MoveTo(There + new Vector3(0, 0, 900), Quaternion.Identity, TimeSpan.Zero);
        _world.Update(Ayla, Gunner.Id, PlayerComponents.Pellets);
        Assert.Equal(Health.Full, Victim.Health.Points);

        _world.Clock.Advance(TimeSpan.FromSeconds(10));
        Victim.MoveTo(Here + new Vector3(0, 0, 20), Quaternion.Identity, TimeSpan.Zero);
        _world.Update(Ayla, Gunner.Id, PlayerComponents.Pellets);

        Assert.Equal(Health.Full - (2 * SwivelGunEntity.DamagePerPellet), Victim.Health.Points);
        Assert.Equal(18, Swivel.Contents.Items.Single().Stack.Amount);
    }

    private static BulletImpact Hit(PlayerEntity player) => new(player.Id, Middle, DamageMultiplier: 1);

    private static StoredShip Ship(WorldPosition position, params StoredAttachment[] parts) =>
        new(new ShipFrame("Boat", Wide, [new ItemStack(TestItems.Iron, 10)]), position, Quaternion.Identity, parts);

    private static StoredAttachment Gun(string type, ItemType shells) => new(
        new ShipPart(Parts.Find(type)!, Design: null, [new ItemStack(TestItems.Iron)])
        {
            Contents = [new Item(1, new ItemStack(shells, 20), new GridPosition(0, 0))],
        },
        Parent: null,
        Middle,
        Middle);

    private void Start(WorldOptions options)
    {
        _world = new WorldFixture(options);
        _world.Ships.Saved = new StoredShips(
            [Ship(Here, Gun("cannon", TestItems.CannonShell), Gun("swivel", TestItems.SwivelShell)), Ship(There)], []);
        _world.Events.Publish(new WorldStarted());
        foreach ((ClientId client, string name) in new[] { (Ayla, "Ayla"), (Bram, "Bram") })
        {
            _world.Enter(client, new Character(CharacterUid.New(), name));
            foreach (string prefab in new[] { "ShipFrame", "CannonPrefab", "SwivelPrefab", WorldFixture.OtherPlayer.Name })
            {
                _world.Events.Publish(new PrefabLoaded(client, new Prefab(prefab)));
            }
        }
    }

    private void Use(GunEntity gun, Purpose purpose)
    {
        _world.InteractionProtocol.Used = gun.Id;
        _world.InteractionProtocol.Purpose = purpose;
        _world.Update(Ayla, Gunner.Id, PlayerComponents.Interaction);
        _world.InteractionProtocol.Used = null;
    }

    private void Fire(WorldPosition at)
    {
        _world.GunProtocol.Input = new GunnerInput(at, Fires: true);
        _world.Update(Ayla, Gunner.Id, PlayerComponents.Aiming);
    }

    private void LetFly() =>
        _world.Events.Publish(new PhysicsDue(TimeSpan.FromMilliseconds(250), _world.Clock.GetUtcNow() + TimeSpan.FromMilliseconds(250)));
}
