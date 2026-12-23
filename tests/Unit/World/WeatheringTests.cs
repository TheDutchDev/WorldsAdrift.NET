using System.Numerics;
using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.Ships;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Ships;
using WorldsAdrift.Domain.World.Weather;
using WorldsAdrift.Unit.Items;
using WorldsAdrift.Unit.Ships;

namespace WorldsAdrift.Unit.World;

public sealed class WeatheringTests
{
    private const int RepairSlot = 1;

    private static readonly ClientId Client = new(7);
    private static readonly FakeShipPartCatalog Parts = new();
    private static readonly WorldPosition InTheWall = new(50, 100, 0);
    private static readonly WorldPosition NextToTheWall = new(900, 100, 0);

    [Fact]
    public void Sand_wears_everything_until_nothing_is_left()
    {
        WorldFixture world = WorldWith(WallKind.SandStorm, InTheWall);
        ShipEntity ship = Assert.Single(world.Find<ShipEntity>());
        ShipPartEntity core = Assert.Single(ship.Parts, part => part.Type.Kind == ShipPartKind.Core);

        Pass(world, seconds: 10);
        Assert.Equal(30, core.Condition!.Damage);
        Assert.Equal(30, ship.Condition!.Damage);
        Assert.True(ship.CanFly);

        Pass(world, seconds: 220);
        Assert.False(ship.CanFly);

        Pass(world, seconds: 60);
        Assert.Empty(ship.Parts);
        Assert.Empty(world.EntitiesOf("CorePrefab"));

        Pass(world, seconds: 400);
        Assert.Empty(world.Find<ShipEntity>());
    }

    [Fact]
    public void Lightning_strikes_ships_in_a_storm()
    {
        WorldFixture world = WorldWith(WallKind.StormRift, InTheWall);
        ShipEntity ship = Assert.Single(world.Find<ShipEntity>());

        Pass(world, seconds: 30);

        Assert.True(ship.Condition!.Damage > 0);
    }

    [Theory]
    [InlineData(WallKind.StormRift)]
    [InlineData(WallKind.SandStorm)]
    public void Nothing_happens_outside_of_a_wall(WallKind kind)
    {
        WorldFixture world = WorldWith(kind, NextToTheWall);

        Pass(world, seconds: 30);

        Assert.All(world.Find<ShipPartEntity>(), part => Assert.Equal(0, part.Condition!.Damage));
    }

    [Fact]
    public void A_repair_takes_the_material_of_the_casing()
    {
        WorldFixture world = WorldWith(WallKind.SandStorm, InTheWall);
        PlayerEntity player = Assert.Single(world.Find<PlayerEntity>());
        ShipPartEntity core = Assert.Single(world.Find<ShipPartEntity>(), part => part.Type.Kind == ShipPartKind.Core);
        core.Condition!.Worsen(100);

        player.SelectedHotBarSlot = RepairSlot;
        world.SalvagerProtocol.Shots.Add(new(core.Id, core.Position));
        world.Update(Client, player.Id, PlayerComponents.Salvager);

        Assert.Equal(60, core.Condition.Damage);
        Assert.Equal(9, player.Inventory.Count("iron"));

        for (int i = 0; i < 5; i++)
        {
            world.Update(Client, player.Id, PlayerComponents.Salvager);
        }

        Assert.Equal(0, core.Condition.Damage);
        Assert.Equal(7, player.Inventory.Count("iron"));
    }

    private static WorldFixture WorldWith(WallKind kind, WorldPosition place)
    {
        FakeWorldAtlas atlas = new();
        atlas.Walls.Add(new WeatherWall(kind, new WorldPosition(0, 0, -5000), new WorldPosition(0, 0, 5000)));
        WorldFixture world = new(new WorldOptions { StartingItems = new Dictionary<string, int> { ["iron"] = 10 } }, atlas: atlas);
        LocalPlace middle = new(Vector3.Zero, Quaternion.Identity);
        world.Ships.Saved = new StoredShips(
            [
                new StoredShip(
                    new ShipFrame("Boat", new HullDrawing().Add(0, 0, 4).ToHull(), [new ItemStack(TestItems.Iron, 10)]),
                    place,
                    Quaternion.Identity,
                    [new StoredAttachment(new ShipPart(Parts.Find("core")!, Design: null, [new ItemStack(TestItems.Iron)]), Parent: null, middle, middle)]),
            ],
            []);
        world.Events.Publish(new WorldStarted());
        world.Enter(Client, new Character(CharacterUid.New()));
        foreach (string prefab in (string[])["ShipFrame", "CorePrefab"])
        {
            world.Events.Publish(new PrefabLoaded(Client, new Prefab(prefab)));
        }

        return world;
    }

    private static void Pass(WorldFixture world, int seconds)
    {
        for (int i = 0; i < seconds; i++)
        {
            world.Events.Publish(new SecondPassed(TimeSpan.FromSeconds(1)));
        }
    }
}
