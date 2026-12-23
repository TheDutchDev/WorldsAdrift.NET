using System.Numerics;
using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.Ships;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Physics;
using WorldsAdrift.Domain.World.Placed;
using WorldsAdrift.Domain.World.Ships;
using WorldsAdrift.Domain.World.Ships.Flight;
using WorldsAdrift.Unit.Items;
using WorldsAdrift.Unit.Ships;

namespace WorldsAdrift.Unit.World;

public sealed class FlyingTests
{
    private const int Fuel = 200;
    private const int Spare = 201;
    private const int Bottle = 202;
    private const int Shard = 203;

    private static readonly ClientId Client = new(7);
    private static readonly TimeSpan Tick = TimeSpan.FromMilliseconds(250);
    private static readonly FakeShipPartCatalog Parts = new();
    private static readonly LocalPlace Middle = new(Vector3.Zero, Quaternion.Identity);
    private static readonly PlacedItem Yard = new(new ItemStack(TestItems.Shipyard), new WorldPosition(10, 5, 20), Quaternion.Identity, Contents: []);
    private static readonly Hull Wide = new HullDrawing().Add(0, 0, 4).ToHull();

    private readonly WorldFixture _world = new(new WorldOptions());

    public FlyingTests()
    {
        _world.Placed.Saved = [Yard];
        _world.Ships.Saved = new StoredShips(
            [
                new StoredShip(
                    new ShipFrame("Boat", Wide, [new ItemStack(TestItems.Iron, 10)]),
                    new ShipyardEntity(new EntityId(1), Yard).BerthOf(Wide),
                    Quaternion.Identity,
                    [Stored("helm"), Stored("core"), Stored("sail"), Stored("generator"), Stored("stove"), Stored("stool")]),
            ],
            []);
        _world.Inventories.Saved[Ayla.Uid] = [new Item(Fuel, new ItemStack(TestItems.Fuel, 100), new GridPosition(0, 4)), new Item(Spare, new ItemStack(TestItems.Fuel, 30), new GridPosition(2, 4)), new Item(Bottle, new ItemStack(TestItems.Moonshine, 5), new GridPosition(4, 4)), new Item(Shard, new ItemStack(TestItems.AtlasShard, 3), new GridPosition(6, 4))];
        _world.Events.Publish(new WorldStarted());
        _world.Enter(Client, Ayla);
        foreach (string prefab in (string[])["ShipFrame", "ShipyardOnGround", "HelmPrefab", "CorePrefab", "SailPrefab", "GeneratorPrefab", "StovePrefab", "StoolPrefab"])
        {
            _world.Events.Publish(new PrefabLoaded(Client, new Prefab(prefab)));
        }
    }

    private Character Ayla { get; } = new(CharacterUid.New(), "Ayla");

    private ShipEntity Ship => (ShipEntity)Only("ShipFrame");

    private ShipyardEntity Shipyard => (ShipyardEntity)Only("ShipyardOnGround");

    [Fact]
    public void The_one_at_the_helm_steers_the_ship()
    {
        Use("HelmPrefab");
        Assert.Same(Ship, _world.FlightProtocol.Piloted);
        Assert.NotNull(Ship.Dock);

        Steer(Steering.Neutral with { Vertical = 1, Throttle = 0.5f });

        Assert.Null(Ship.Dock);
        Assert.Null(Shipyard.DockedShip);
        Assert.True(_world.Physics.Falling.ContainsKey(Ship.Id));

        Let(go: true);
        Assert.Null(_world.FlightProtocol.Piloted);
        Assert.Equal(Steering.Neutral with { Throttle = 0.5f }, Ship.Steering);
    }

    [Fact]
    public void Using_the_helm_again_lets_go_of_it()
    {
        Use("HelmPrefab");
        Use("HelmPrefab");

        Assert.Null(_world.FlightProtocol.Piloted);
        Assert.Null(((HelmEntity)Only("HelmPrefab")).User);
    }

    [Fact]
    public void The_ship_carries_its_pilot_along()
    {
        PlayerEntity pilot = _world.SessionOf(Client).Player;
        TakeOff();
        Assert.Same(Ship, _world.MovementProtocol.Footing!.Ship);
        Vector3 behindTheWheel = ((HelmEntity)Only("HelmPrefab")).PlaceForUser.Position;

        Ship.MoveTo(new WorldPosition(500, 60, 0), Quaternion.CreateFromAxisAngle(Vector3.UnitY, MathF.PI / 2), Tick);
        WorldPosition expected = Ship.Position + new Vector3(behindTheWheel.Z, behindTheWheel.Y, 0);
        _world.MovementProtocol.Movement = new(WorldPosition.Origin, null);
        Update(PlayerComponents.Movement);
        Assert.True((pilot.Position - expected).Length() < 0.01f);

        Let(go: true);
        Assert.Null(_world.MovementProtocol.Footing);
        Assert.True((pilot.Position - expected).Length() < 0.01f);
        Update(PlayerComponents.Movement);
        Assert.Equal(WorldPosition.Origin, pilot.Position);
    }

    [Fact]
    public void A_pilot_is_free_when_the_ship_breaks()
    {
        TakeOff();

        _world.DamageControl.Harm(Ship, Ship.Condition.Most);

        Assert.Null(_world.SessionOf(Client).Player.Using);
        Assert.Null(_world.SessionOf(Client).Player.Footing);
        Assert.Null(_world.FlightProtocol.Piloted);
    }

    [Fact]
    public void Nobody_steers_from_elsewhere()
    {
        Steer(Steering.Neutral with { Throttle = 1 });

        Assert.Equal(Steering.Neutral, Ship.Steering);
        Assert.NotNull(Ship.Dock);
    }

    [Fact]
    public void A_flying_ship_is_pushed_and_shown()
    {
        TakeOff();
        WorldPosition above = Ship.Position + new Vector3(0, 3, 0);
        _world.Physics.Moved[Ship.Id] = new BodyMotion(above, Quaternion.Identity, Vector3.UnitY, Vector3.Zero, IsAtRest: false);
        _world.Drain();

        _world.Events.Publish(new PhysicsDue(Tick, DateTimeOffset.UnixEpoch));

        Assert.True(_world.Physics.Pushed[Ship.Id].Force.Y > 0);
        Assert.Equal(above, Ship.Position);
        Assert.Contains($"update {Ship.Id.Value}: {FakeFlightProtocol.Motion.Value}", _world.Drain());
    }

    [Fact]
    public void A_ship_without_a_pilot_returns_to_the_shipyard()
    {
        TakeOff();
        WorldPosition berth = Shipyard.BerthOf(Wide);
        Steer(Steering.Neutral);
        Let(go: true);
        _world.Physics.Moved[Ship.Id] = BodyMotion.Still(berth + new Vector3(10, 0, 0), Quaternion.Identity);
        _world.Events.Publish(new PhysicsDue(Tick, DateTimeOffset.UnixEpoch));
        Assert.True(_world.Physics.Pushed[Ship.Id].Force.X < 0);
        Assert.Null(Ship.Dock);

        _world.Physics.Moved[Ship.Id] = BodyMotion.Still(berth + new Vector3(0.1f, 0, 0), Quaternion.Identity);
        _world.Events.Publish(new PhysicsDue(Tick, DateTimeOffset.UnixEpoch));

        Assert.Same(Shipyard, Ship.Dock);
        Assert.True(_world.Physics.Standing.ContainsKey(Ship.Id));
        Assert.Equal(berth, Assert.Single(_world.Ships.Saved.Ships).Position);
    }

    [Fact]
    public void Ships_wait_while_nobody_is_there()
    {
        TakeOff();
        ShipEntity ship = Ship;
        _world.Physics.Moved[ship.Id] = new BodyMotion(
            ship.Position, Quaternion.Identity, new Vector3(0, 0, 9), Vector3.Zero, IsAtRest: false);
        _world.Events.Publish(new ClientDisconnected(Client));

        _world.Events.Publish(new PhysicsDue(Tick, DateTimeOffset.UnixEpoch));

        Assert.True(_world.Physics.Standing.ContainsKey(ship.Id));
    }

    [Fact]
    public void Using_a_sail_unfolds_it_but_the_shipyard_holds_the_ship()
    {
        Use("SailPrefab");

        Assert.True(((SailEntity)Only("SailPrefab")).IsUnfurled);
        Assert.NotNull(Ship.Dock);

        _world.Clock.Advance(TimeSpan.FromSeconds(3));
        Use("SailPrefab");
        Assert.False(((SailEntity)Only("SailPrefab")).IsUnfurled);
    }

    [Fact]
    public void Using_a_sail_again_while_it_unfolds_does_not_close_it()
    {
        Use("SailPrefab");
        _world.Clock.Advance(TimeSpan.FromSeconds(1));
        Use("SailPrefab");

        Assert.True(((SailEntity)Only("SailPrefab")).IsUnfurled);
    }

    [Fact]
    public void A_generator_takes_fuel_until_it_is_full()
    {
        Use("GeneratorPrefab");

        Assert.Equal(100, Ship.Fuel);
        Assert.Equal(30, _world.PlayerInventory.Find(Spare)!.Stack.Amount);

        Use("GeneratorPrefab");
        Assert.Equal(30, _world.PlayerInventory.Find(Spare)!.Stack.Amount);
    }

    [Fact]
    public void Moonshine_makes_the_engines_stronger_for_a_while()
    {
        Use("GeneratorPrefab", Purpose.Boost);
        Use("GeneratorPrefab", Purpose.Boost);

        Assert.True(Ship.Boost.IsActive);
        Assert.Equal(0, Ship.Fuel);
        Assert.Equal(4, _world.PlayerInventory.Find(Bottle)!.Stack.Amount);

        _world.Queue.RunAll<ShipEffectEnded>(_world.Events);
        Assert.False(Ship.Boost.IsActive);
    }

    [Fact]
    public void The_core_shakes_off_who_hangs_on_the_ship()
    {
        Use("CorePrefab");
        Use("CorePrefab");

        Assert.True(Ship.Pulse.IsActive);
        Assert.False(Ship.Boost.IsActive);
        Assert.Equal(2, _world.PlayerInventory.Find(Shard)!.Stack.Amount);

        _world.Queue.RunAll<ShipEffectEnded>(_world.Events);
        Assert.False(Ship.Pulse.IsActive);
    }

    [Fact]
    public void A_stove_is_a_place_to_cook()
    {
        Use("StovePrefab");

        var stove = (ShipStationEntity)Only("StovePrefab");
        PlayerEntity player = _world.SessionOf(Client).Player;
        Assert.Same(player, stove.User);
        Assert.Same(player, stove.Crafter);
        Assert.NotNull(stove.Workbench);
    }

    [Fact]
    public void A_player_can_sit_down_and_get_up()
    {
        var stool = (SeatEntity)Only("StoolPrefab");

        Use("StoolPrefab");
        Assert.Same(_world.SessionOf(Client).Player, stool.User);
        Assert.Same(stool, _world.FlightProtocol.Seat);
        Assert.Equal(stool.Position, stool.User!.Position);
        Assert.False(stool.CanBeMoved);

        Let(go: true);
        Assert.Null(stool.User);
        Assert.Null(_world.FlightProtocol.Seat);
    }

    private static StoredAttachment Stored(string type) =>
        new(new ShipPart(Parts.Find(type)!, Design: null, [new ItemStack(TestItems.Iron)]), Parent: null, Middle, Middle);

    private void TakeOff()
    {
        Use("HelmPrefab");
        Steer(Steering.Neutral with { Vertical = 1 });
    }

    private void Steer(Steering steering)
    {
        _world.FlightProtocol.Request = steering;
        Update(PlayerComponents.Steering);
    }

    private void Let(bool go)
    {
        _world.InteractionProtocol.IsReleased = go;
        Update(PlayerComponents.Interaction);
        _world.InteractionProtocol.IsReleased = false;
    }

    private void Use(string prefab, Purpose purpose = Purpose.Operate)
    {
        _world.InteractionProtocol.Purpose = purpose;
        _world.InteractionProtocol.Used = Only(prefab).Id;
        Update(PlayerComponents.Interaction);
        _world.InteractionProtocol.Used = null;
    }

    private void Update(ComponentId component) => _world.Update(Client, Only("Traveller").Id, component);

    private WorldEntity Only(string prefab) => _world.Find(Assert.Single(_world.EntitiesOf(prefab)));
}
