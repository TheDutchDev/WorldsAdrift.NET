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
using WorldsAdrift.Domain.World.Weather;
using WorldsAdrift.Unit.Items;
using WorldsAdrift.Unit.Ships;

namespace WorldsAdrift.Unit.World;

public sealed class UnderstormTests
{
    private static readonly ClientId Client = new(7);
    private static readonly FakeShipPartCatalog Parts = new();
    private static readonly WorldPosition Somewhere = new(10, 5, 20);

    private readonly WorldFixture _world = new(new WorldOptions());

    private IslandEntity Island => _world.Find<IslandEntity>().First(island => island.Storm is not null);

    [Fact]
    public void It_comes_within_the_hour_and_is_short()
    {
        Start();
        _world.Enter(Client, new Character(CharacterUid.New(), "Ayla"));
        Assert.InRange(Island.Storm!.UntilStart, TimeSpan.FromMinutes(45), TimeSpan.FromMinutes(60));

        Pass(TimeSpan.FromMinutes(60));
        Assert.True(Island.Storm.IsRaging);

        Pass(Understorm.Duration);
        Assert.False(Island.Storm.IsRaging);
        Assert.InRange(Island.Storm.UntilStart, TimeSpan.FromMinutes(45), TimeSpan.FromMinutes(60));
    }

    [Fact]
    public void It_waits_while_nobody_plays()
    {
        Start();
        TimeSpan before = Island.Storm!.UntilStart;

        Pass(TimeSpan.FromMinutes(60));

        Assert.Equal(before, Island.Storm.UntilStart);
    }

    [Fact]
    public void It_swallows_loose_parts_and_wrecks()
    {
        ShipFrame frame = new("Wreck", new HullDrawing().Add(0, 0, 4).ToHull(), [new ItemStack(TestItems.Iron with { Weight = 1 }, 10)]);
        _world.Ships.Saved = new StoredShips(
            [new StoredShip(frame, Somewhere, Quaternion.Identity, []), new StoredShip(frame, Somewhere, Quaternion.Identity, [Stored("core")])],
            []);
        Start();
        _world.Shipwright.Deliver(PartOf("engine"), Somewhere, Quaternion.Identity);

        _world.Events.Publish(new IslandStruck(Island));

        Assert.Empty(_world.EntitiesOf("EnginePrefab"));
        Assert.True(Assert.Single(_world.Find<ShipEntity>()).CanFly);
    }

    [Fact]
    public void It_damages_shipyards_until_they_break()
    {
        _world.Placed.Saved = [new PlacedItem(new ItemStack(TestItems.Shipyard), Somewhere, Quaternion.Identity, Contents: [])];
        Start();

        _world.Events.Publish(new IslandStruck(Island));

        Assert.Equal(100, Assert.Single(_world.Find<ShipyardEntity>()).Condition.Damage);
        Assert.Equal(100, Assert.Single(_world.Placed.Saved).Damage);

        for (int storm = 0; storm < 9; storm++)
        {
            _world.Events.Publish(new IslandStruck(Island));
        }

        Assert.Empty(_world.Find<ShipyardEntity>());
        Assert.Empty(_world.Placed.Saved);
    }

    private static ShipPart PartOf(string type) => new(Parts.Find(type)!, Design: null, [new ItemStack(TestItems.Iron)]);

    private static StoredAttachment Stored(string type)
    {
        LocalPlace middle = new(Vector3.Zero, Quaternion.Identity);
        return new StoredAttachment(PartOf(type), Parent: null, middle, middle);
    }

    private void Start() => _world.Events.Publish(new WorldStarted());

    private void Pass(TimeSpan time) => _world.Events.Publish(new SecondPassed(time));
}
