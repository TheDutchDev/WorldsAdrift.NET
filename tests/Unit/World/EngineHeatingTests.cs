using System.Numerics;
using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.Crafting;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.Ships;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Ships;
using WorldsAdrift.Unit.Items;
using WorldsAdrift.Unit.Ships;

namespace WorldsAdrift.Unit.World;

public sealed class EngineHeatingTests
{
    private const string HeatUpdate = ": 1300";

    private static readonly ClientId Client = new(7);
    private static readonly LocalPlace Middle = new(Vector3.Zero, Quaternion.Identity);

    private readonly WorldFixture _world = new(new WorldOptions());
    private readonly EngineEntity _engine;

    public EngineHeatingTests()
    {
        ItemStack iron = new(TestItems.Iron, 10);
        Design hot = new(Rarity.Exotic, new Dictionary<string, string>(), new Dictionary<string, int> { ["power"] = 90, ["overheatLimit"] = 10 });
        ShipPart engine = new(new FakeShipPartCatalog().Find("engine")!, hot, [iron]);
        _world.Ships.Saved = new StoredShips(
            [
                new StoredShip(
                    new ShipFrame("Boat", new HullDrawing().Add(0, 0, 4).ToHull(), [iron]), new WorldPosition(0, 100, 0), Quaternion.Identity,
                    [new StoredAttachment(engine, Parent: null, Middle, Middle)]),
            ],
            []);
        _world.Events.Publish(new WorldStarted());
        _world.Enter(Client, new Character(CharacterUid.New(), "Ayla"));
        _world.Events.Publish(new PrefabLoaded(Client, new Prefab("ShipFrame")));
        _world.Events.Publish(new PrefabLoaded(Client, new Prefab(engine.Prefab)));
        _engine = _world.Find<EngineEntity>().Single();
    }

    [Fact]
    public void An_idle_engine_stays_cold()
    {
        _world.Drain();

        Pass(seconds: 5);

        Assert.Equal(0, _engine.Heat.Temperature);
        Assert.DoesNotContain(_world.Drain(), message => message.EndsWith(HeatUpdate, StringComparison.Ordinal));
    }

    [Fact]
    public void An_overheated_engine_stops_until_it_has_cooled_down()
    {
        Run();
        _world.Drain();
        Pass(seconds: 120);
        Assert.Contains(_world.Drain(), message => message.EndsWith(HeatUpdate, StringComparison.Ordinal));
        Assert.True(_engine.Heat.IsOverheated);

        Run();
        Assert.Equal(0, _engine.Spin);

        Pass(seconds: 1800);
        Run();
        Assert.Equal(1, _engine.Spin);
    }

    private void Run() => _engine.Advance(throttle: 1, seconds: 60);

    private void Pass(int seconds)
    {
        foreach (int _ in Enumerable.Range(0, seconds))
        {
            _world.Events.Publish(new SecondPassed(TimeSpan.FromSeconds(1)));
        }
    }
}
