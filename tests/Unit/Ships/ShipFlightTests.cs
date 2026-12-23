using System.Numerics;
using WorldsAdrift.Domain.Ships;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Physics;
using WorldsAdrift.Domain.World.Ships;
using WorldsAdrift.Domain.World.Ships.Flight;
using WorldsAdrift.Domain.World.Weather;

namespace WorldsAdrift.Unit.Ships;

public sealed class ShipFlightTests
{
    private const float Step = 0.05f;

    private static readonly Dictionary<string, int> Strong = new() { ["power"] = 50, ["fuelEfficiency"] = 20, ["airBrake"] = 40 };
    private static readonly WorldPosition Start = new(0, 100, 0);

    private readonly TestShip _ship = new();

    [Fact]
    public void A_ship_floats_when_nobody_steers()
    {
        Push push = Fly();

        Assert.Equal(_ship.Entity.Mass * Earth.Gravity, push.Force.Y, tolerance: 0.1f);
        Assert.Equal(0, push.Torque.Length(), tolerance: 0.001f);
    }

    [Fact]
    public void Going_up_stops_accelerating_at_the_highest_speed()
    {
        float weight = _ship.Entity.Mass * Earth.Gravity;
        _ship.Entity.Steering = Steering.Neutral with { Vertical = 1 };

        Assert.True(Fly(times: 20).Force.Y > weight + (_ship.Entity.Mass * 0.9f));
        Assert.True(Fly(velocity: new Vector3(0, 2.1f, 0), times: 20).Force.Y < weight);
    }

    [Fact]
    public void An_overloaded_ship_gets_no_more_than_its_cores_can_lift()
    {
        ShipEntity heavy = new TestShip(lift: 10).Entity;

        Assert.False(heavy.CanFly);
        Assert.Equal(10 * Earth.Gravity, heavy.Fly(Moving(Vector3.Zero), Air.Calm, Step).Force.Y, tolerance: 0.01f);
    }

    [Fact]
    public void Engines_push_forward_as_long_as_there_is_fuel()
    {
        EngineEntity engine = (EngineEntity)_ship.Add(ShipPartKind.Engine, _ship.Entity.Centre, stats: Strong);
        GeneratorEntity generator = (GeneratorEntity)_ship.Add(ShipPartKind.Generator, Vector3.Zero, fuel: 2);
        _ship.Entity.Steering = Steering.Neutral with { Throttle = 1 };

        Push push = Fly(times: 300);
        Assert.Equal(0.5f, engine.Spin, tolerance: 0.01f);
        Assert.Equal(engine.Power / 2, push.Force.Z, tolerance: 50);
        Assert.InRange(generator.Fuel, 0.1f, 1.9f);

        Fly(times: 1200);
        Assert.Equal(0, generator.Fuel);
        Assert.Equal(0, engine.Spin);
    }

    [Fact]
    public void An_engine_on_one_side_turns_the_ship()
    {
        _ship.Add(ShipPartKind.Engine, _ship.Entity.Centre + new Vector3(4, 0, 0), stats: Strong);
        _ship.Add(ShipPartKind.Generator, Vector3.Zero, fuel: 100);
        _ship.Entity.Steering = Steering.Neutral with { Throttle = 1 };

        Assert.True(Fly(times: 600).Torque.Y < -1000);
    }

    [Fact]
    public void A_wing_turns_only_a_ship_that_moves()
    {
        _ship.Entity.Steering = Steering.Neutral with { Axes = Vector3.UnitY };
        float withoutWing = Fly().Torque.Y;
        _ship.Add(ShipPartKind.Wing, Vector3.Zero, stats: Strong);

        Assert.Equal(withoutWing, Fly().Torque.Y, tolerance: 20);
        Assert.Equal(withoutWing + (250 * 10), Fly(velocity: new Vector3(0, 0, 12)).Torque.Y, tolerance: 20);
    }

    [Fact]
    public void Wings_brake_when_the_throttle_is_pulled_back()
    {
        _ship.Add(ShipPartKind.Wing, _ship.Entity.Centre, stats: Strong);
        Vector3 ahead = new(0, 0, 5);
        float drag = Fly(velocity: ahead).Force.Z;
        _ship.Entity.Steering = Steering.Neutral with { Throttle = -1 };

        Assert.Equal(drag - (5 * 200), Fly(velocity: ahead).Force.Z, tolerance: 1);
    }

    [Fact]
    public void A_sail_pushes_along_the_length_of_the_ship()
    {
        SailEntity sail = (SailEntity)_ship.Add(ShipPartKind.Sail, _ship.Entity.Centre);
        Assert.Equal(0, Fly(air: Air.Breezy(new Vector3(1, 0, 3))).Force.Z);

        sail.Turn(DateTimeOffset.UnixEpoch);
        Push push = Fly(air: Air.Breezy(new Vector3(1, 0, 3)));

        Assert.True(push.Force.Z > 100);
        Assert.Equal(0, push.Force.X, tolerance: 0.01f);
    }

    [Fact]
    public void A_tilted_ship_turns_itself_upright()
    {
        BodyMotion tilted = Moving(Vector3.Zero) with { Rotation = Quaternion.CreateFromAxisAngle(Vector3.UnitZ, 0.5f) };

        Assert.True(_ship.Entity.Fly(tilted, Air.Calm, Step).Torque.Z < -100);
    }

    [Fact]
    public void A_ship_glides_to_its_berth()
    {
        Push push = _ship.Entity.Glide(Moving(Vector3.Zero), Start + new Vector3(10, 0, 0));

        Assert.True(push.Force.X > 0);
        Assert.Equal(_ship.Entity.Mass * Earth.Gravity, push.Force.Y, tolerance: 0.1f);
    }

    [Fact]
    public void A_wall_carries_a_ship_along_and_turns_it()
    {
        WeatherWall wall = new(WallKind.SandStorm, new WorldPosition(-5000, 0, 0), new WorldPosition(5000, 0, 0));
        Vector3 stream = wall.WindAt(Start);

        Push push = Fly(air: new Air(stream, stream, new Squall(wall, Distance: 0)), times: 200);

        Assert.True(push.Force.X > 0);
        Assert.True(push.Torque.Y > 0);
    }

    [Fact]
    public void A_gust_grows_and_fades()
    {
        WeatherWall wall = new(WallKind.WindRift, new WorldPosition(-5000, 0, 0), new WorldPosition(5000, 0, 0));
        Air air = new(Vector3.Zero, Vector3.Zero, new Squall(wall, Distance: 0));
        float calm = Fly().Force.Y;

        float[] blows = [.. Enumerable.Range(0, 40).Select(_ => calm - Fly(air: air).Force.Y)];

        int worst = Array.IndexOf(blows, blows.Max());
        Assert.InRange(worst, 3, 7);
        Assert.True(blows[0] < blows[worst] / 4);
        Assert.Equal(0, blows[^1], tolerance: 1f);
        Assert.Equal(wall.Force.Big.Strength + wall.Force.Small.Strength, blows.Sum() * Step, tolerance: 500);
    }

    [Fact]
    public void Broken_parts_do_nothing()
    {
        ShipPartEntity engine = _ship.Add(ShipPartKind.Engine, _ship.Entity.Centre, stats: Strong);
        _ship.Add(ShipPartKind.Generator, Vector3.Zero, fuel: 2);
        _ship.Entity.Steering = Steering.Neutral with { Throttle = 1 };
        engine.Condition.Worsen(engine.Condition.Most - 1);

        Assert.Equal(0, Fly(times: 300).Force.Z);
    }

    /// <summary>Players of the original game measured a speed in knots of 50 times the root of twice the power per kilogram.</summary>
    [Fact]
    public void A_ship_goes_as_fast_as_in_the_original()
    {
        const float knotsPerMetrePerSecond = 1.944f;
        const int power = 150;
        AddEngines(power);
        float speed = 50 * MathF.Sqrt(2 * power / _ship.Entity.Mass) / knotsPerMetrePerSecond;

        Assert.True(Fly(velocity: new Vector3(0, 0, speed - 1), times: 1000).Force.Z > 0);
        Assert.True(Fly(velocity: new Vector3(0, 0, speed + 1)).Force.Z < 0);
    }

    /// <summary>They also wrote that a wind rift takes about 60 power, and that 32 is not enough.</summary>
    [Theory]
    [InlineData(32, false)]
    [InlineData(70, true)]
    public void A_wind_rift_takes_strong_engines(int power, bool succeeds)
    {
        AddEngines(power);
        Air rift = Air.Calm with { Stream = new Vector3(0, 0, -WallForce.Of(WallKind.WindRift).Wind) };

        Assert.Equal(succeeds, Fly(air: rift, times: 1000).Force.Z > 0);
    }

    private void AddEngines(int power)
    {
        _ship.Add(ShipPartKind.Engine, _ship.Entity.Centre, stats: new Dictionary<string, int> { ["power"] = power, ["fuelEfficiency"] = 50 });
        _ship.Add(ShipPartKind.Generator, Vector3.Zero, fuel: 100);
        _ship.Entity.Steering = Steering.Neutral with { Throttle = 1 };
    }

    private static BodyMotion Moving(Vector3 velocity) => new(Start, Quaternion.Identity, velocity, Vector3.Zero, IsAtRest: false);

    private Push Fly(Vector3 velocity = default, Air? air = null, int times = 1)
    {
        Push push = default;
        for (int i = 0; i < times; i++)
        {
            push = _ship.Entity.Fly(Moving(velocity), air ?? Air.Calm, Step);
        }

        return push;
    }
}
