using System.Numerics;
using WorldsAdrift.Domain.Ships;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Physics;
using WorldsAdrift.Domain.World.Ships;
using WorldsAdrift.Domain.World.Ships.Flight;
using WorldsAdrift.Physics;
using WorldsAdrift.Unit.Ships;

namespace WorldsAdrift.Unit.Physics;

/// <summary>Flies a ship with the real physics.</summary>
public sealed class FlightTests : IDisposable
{
    private static readonly TimeSpan Step = TimeSpan.FromMilliseconds(50);

    private readonly BepuPhysicsEngine _engine = new(new FlatTerrain(), new GameWorld(new Prefab("island"), WorldPosition.Origin));
    private readonly TestShip _ship = new();

    public FlightTests() =>
        _engine.Drop(_ship.Entity.Id, _ship.Entity.Body, BodyMotion.Still(_ship.Entity.Position, _ship.Entity.Rotation));

    public void Dispose() => _engine.Dispose();

    [Fact]
    public void A_ship_stays_in_the_air_by_itself()
    {
        BodyMotion motion = Fly(seconds: 20);

        Assert.True(motion.IsStill);
        Assert.Equal(_ship.Entity.Position.Y, motion.Position.Y, tolerance: 0.05);
    }

    [Fact]
    public void The_pilot_takes_it_up_and_around()
    {
        _ship.Entity.Steering = new Steering(Vector3.UnitY, Vertical: 1, Throttle: 0);

        BodyMotion motion = Fly(seconds: 10);

        Assert.InRange(motion.Position.Y - _ship.Entity.Position.Y, 12, 20);
        Assert.InRange(motion.Velocity.Y, 1.5f, 2.3f);
        Assert.True(motion.Spin.Y > 0.05f);
        Assert.True(Vector3.Transform(Vector3.UnitY, motion.Rotation).Y > 0.99f);
    }

    [Fact]
    public void Engines_bring_it_to_a_steady_speed()
    {
        _ship.Add(ShipPartKind.Engine, _ship.Entity.Centre, stats: new Dictionary<string, int> { ["power"] = 50 });
        _ship.Add(ShipPartKind.Generator, Vector3.Zero, fuel: 100);
        _ship.Entity.Steering = Steering.Neutral with { Throttle = 1 };

        float afterOneMinute = Fly(seconds: 60).Velocity.Length();

        Assert.InRange(afterOneMinute, 5, 40);
        Assert.Equal(afterOneMinute, Fly(seconds: 5).Velocity.Length(), tolerance: 0.5f);
    }

    [Fact]
    public void It_reaches_its_berth_without_overshooting()
    {
        WorldPosition berth = _ship.Entity.Position + new Vector3(20, -5, 10);
        float furthest = 0;
        for (TimeSpan time = TimeSpan.Zero; time < TimeSpan.FromSeconds(30); time += Step)
        {
            _engine.Push(_ship.Entity.Id, _ship.Entity.Glide(Motion, berth));
            _engine.Advance(Step);
            furthest = MathF.Max(furthest, (float)(Motion.Position.X - _ship.Entity.Position.X));
        }

        Assert.True((berth - Motion.Position).Length() < 0.2f);
        Assert.True(furthest < 21);
    }

    private BodyMotion Motion => _engine.MotionOf(_ship.Entity.Id)!;

    private BodyMotion Fly(double seconds)
    {
        for (TimeSpan time = TimeSpan.Zero; time < TimeSpan.FromSeconds(seconds); time += Step)
        {
            _engine.Push(_ship.Entity.Id, _ship.Entity.Fly(Motion, Vector3.Zero, (float)Step.TotalSeconds));
            _engine.Advance(Step);
        }

        return Motion;
    }
}
