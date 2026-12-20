using System.Numerics;
using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.Ships;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Placed;
using WorldsAdrift.Domain.World.Physics;
using WorldsAdrift.Domain.World.Ships;
using WorldsAdrift.Domain.World.Ships.Flight;
using WorldsAdrift.Unit.Items;
using WorldsAdrift.Unit.Ships;

namespace WorldsAdrift.Unit.World;

public sealed class FlyingTests
{
    private const int Fuel = 200;
    private const int Spare = 201;

    private static readonly ClientId Client = new(7);
    private static readonly TimeSpan Tick = TimeSpan.FromMilliseconds(250);
    private static readonly FakeShipPartCatalog Parts = new();
    private static readonly LocalPlace Middle = new(Vector3.Zero, Quaternion.Identity);
    private static readonly PlacedItem Yard = new(new ItemStack(TestItems.Shipyard), new WorldPosition(10, 5, 20), Quaternion.Identity, Contents: []);
    private static readonly Hull Wide = new HullDrawing().Add(0, 0, 4).ToHull();

    private readonly WorldFixture _world = new(new WorldOptions { IslandPrefab = "island" });

    public FlyingTests()
    {
        _world.Placed.Saved = [Yard];
        _world.Ships.Saved = new StoredShips(
            [
                new StoredShip(
                    new ShipFrame("Boat", Wide, [new ItemStack(TestItems.Iron, 10)]),
                    new ShipyardEntity(new EntityId(1), Yard).BerthOf(Wide),
                    Quaternion.Identity,
                    [Stored("helm"), Stored("core"), Stored("sail"), Stored("generator")]),
            ],
            []);
        _world.Inventories.Saved[Ayla.Uid] = [new Item(Fuel, new ItemStack(TestItems.Fuel, 100), new GridPosition(0, 4)), new Item(Spare, new ItemStack(TestItems.Fuel, 30), new GridPosition(2, 4))];
        _world.Events.Publish(new WorldStarted());
        _world.Enter(Client, Ayla);
        foreach (string prefab in (string[])["ShipFrame", "ShipyardOnGround", "HelmPrefab", "CorePrefab", "SailPrefab", "GeneratorPrefab"])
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

        Use("SailPrefab");
        Assert.False(((SailEntity)Only("SailPrefab")).IsUnfurled);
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

    private void Use(string prefab)
    {
        _world.InteractionProtocol.Used = Only(prefab).Id;
        Update(PlayerComponents.Interaction);
        _world.InteractionProtocol.Used = null;
    }

    private void Update(ComponentId component) => _world.Update(Client, Only("Traveller").Id, component);

    private WorldEntity Only(string prefab) => _world.Find(Assert.Single(_world.EntitiesOf(prefab)));
}
