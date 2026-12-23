using System.Numerics;
using WorldsAdrift.Domain.Crafting;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.Ships;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Physics;
using WorldsAdrift.Domain.World.Ships;
using WorldsAdrift.Unit.Items;
using WorldsAdrift.Unit.Ships;

namespace WorldsAdrift.Unit.World;

public sealed class BoostTests
{
    private static readonly DateTimeOffset Now = DateTimeOffset.UnixEpoch;
    private static readonly LocalPlace Middle = new(Vector3.Zero, Quaternion.Identity);

    [Theory]
    [InlineData(5, 160)]
    [InlineData(200, 12_800)]
    public void An_engine_gets_thrust_for_its_quality(int quality, float extra)
    {
        (ShipEntity ship, EngineEntity engine) = Build(quality);
        engine.Advance(throttle: 1, seconds: 60);
        float before = engine.Force.Length();

        ship.Boost.Begin(Now);

        Assert.Equal(before + extra, engine.Force.Length(), tolerance: 1);
    }

    [Fact]
    public void A_good_engine_follows_the_throttle_faster()
    {
        (ShipEntity ship, EngineEntity engine) = Build(quality: 200);
        ship.Boost.Begin(Now);

        engine.Advance(throttle: 1, seconds: 1);

        Assert.Equal(0.5f, engine.Spin, tolerance: 0.001f);
    }

    private static (ShipEntity Ship, EngineEntity Engine) Build(int quality)
    {
        ItemStack iron = new(TestItems.Iron, 10);
        ShipEntity ship = new(
            new EntityId(1), new ShipFrame("Boat", new HullDrawing().Add(0, 0, 4).ToHull(), [iron]), WorldPosition.Origin, Quaternion.Identity);
        Design design = new(Rarity.Common, new Dictionary<string, string>(), new Dictionary<string, int> { ["power"] = 50, ["boost"] = quality });
        ShipPart part = new(new FakeShipPartCatalog().Find("engine")!, design, [iron]);
        EngineEntity engine = new(new EntityId(2), part, WorldPosition.Origin, Quaternion.Identity);
        ship.Attach(engine, ship, Middle, Middle);
        return (ship, engine);
    }
}
