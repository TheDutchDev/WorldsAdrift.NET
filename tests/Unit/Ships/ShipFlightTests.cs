using System.Numerics;
using WorldsAdrift.Domain.Ships;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Physics;
using WorldsAdrift.Domain.World.Ships;
using WorldsAdrift.Domain.World.Ships.Flight;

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
        Assert.Equal(10 * Earth.Gravity, heavy.Fly(Moving(Vector3.Zero), Vector3.Zero, Step).Force.Y, tolerance: 0.01f);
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

        Fly(times: 600);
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
        Assert.Equal(0, Fly(wind: new Vector3(1, 0, 3)).Force.Z);

        sail.IsUnfurled = true;
        Push push = Fly(wind: new Vector3(1, 0, 3));

        Assert.True(push.Force.Z > 100);
        Assert.Equal(0, push.Force.X, tolerance: 0.01f);
    }

    [Fact]
    public void A_tilted_ship_turns_itself_upright()
    {
        BodyMotion tilted = Moving(Vector3.Zero) with { Rotation = Quaternion.CreateFromAxisAngle(Vector3.UnitZ, 0.5f) };

        Assert.True(_ship.Entity.Fly(tilted, Vector3.Zero, Step).Torque.Z < -100);
    }

    [Fact]
    public void A_ship_glides_to_its_berth()
    {
        Push push = _ship.Entity.Glide(Moving(Vector3.Zero), Start + new Vector3(10, 0, 0));

        Assert.True(push.Force.X > 0);
        Assert.Equal(_ship.Entity.Mass * Earth.Gravity, push.Force.Y, tolerance: 0.1f);
    }

    private static BodyMotion Moving(Vector3 velocity) => new(Start, Quaternion.Identity, velocity, Vector3.Zero, IsAtRest: false);

    private Push Fly(Vector3 velocity = default, Vector3 wind = default, int times = 1)
    {
        Push push = default;
        for (int i = 0; i < times; i++)
        {
            push = _ship.Entity.Fly(Moving(velocity), wind, Step);
        }

        return push;
    }
}
