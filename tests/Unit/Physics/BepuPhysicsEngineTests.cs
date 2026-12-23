using System.Numerics;
using WorldsAdrift.Application.World.Physics;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Physics;
using WorldsAdrift.Physics;

namespace WorldsAdrift.Unit.Physics;

public sealed class BepuPhysicsEngineTests : IDisposable
{
    private static readonly EntityId Thing = new(5);
    private static readonly EntityId Support = new(6);
    private static readonly TimeSpan Step = TimeSpan.FromMilliseconds(50);

    private readonly BepuPhysicsEngine _engine = new();

    public BepuPhysicsEngineTests() => _engine.AddGround(Plain.Corners, WorldPosition.Origin);

    public void Dispose() => _engine.Dispose();

    [Fact]
    public void Things_fall_as_fast_as_in_the_game()
    {
        _engine.Drop(Thing, Cube(), BodyMotion.Still(new WorldPosition(0, 100, 0), Quaternion.Identity));

        Run(seconds: 1);

        Assert.Equal(100 - (9.81 / 2), _engine.MotionOf(Thing)!.Position.Y, tolerance: 0.15);
    }

    [Fact]
    public void Things_come_to_rest_on_the_ground_and_then_stay_quiet()
    {
        _engine.Drop(Thing, Cube(), BodyMotion.Still(new WorldPosition(1, 3, 2), Quaternion.Identity));

        BodyMotion last = Run(seconds: 5)!;

        Assert.True(last.IsAtRest);
        Assert.Equal(0.5, last.Position.Y, tolerance: 0.05);
        Assert.Empty(_engine.Advance(Step));
    }

    [Fact]
    public void An_uneven_shape_keeps_its_own_origin()
    {
        BodyModel lopsided = new("lopsided", Mass: 1, Drag: 0, Friction: 0.6f, [Part(CollisionShape.Box, new Vector3(0, 3, 0), new Vector3(1, 1, 1))]);

        _engine.Drop(Thing, lopsided, BodyMotion.Still(WorldPosition.Origin, Quaternion.Identity));

        Assert.Equal(WorldPosition.Origin, _engine.MotionOf(Thing)!.Position);
        Assert.Equal(-2.5, Run(seconds: 5)!.Position.Y, tolerance: 0.05);
    }

    [Theory]
    [InlineData(CollisionShape.Capsule)]
    [InlineData(CollisionShape.Ball)]
    [InlineData(CollisionShape.Cylinder)]
    public void Things_rest_on_what_stands_there_until_that_is_gone(CollisionShape shape)
    {
        _engine.Place(Support, Cube(), new WorldPosition(0, 0.5, 0), Quaternion.Identity);
        _engine.Drop(Thing, new BodyModel("ball", 1, 0, 0.6f, [Part(shape, Vector3.Zero, new Vector3(0.4f, 0.4f, 0.4f))]), BodyMotion.Still(new WorldPosition(0, 1.3, 0), Quaternion.Identity));
        Run(seconds: 2);
        Assert.Equal(1.2, _engine.MotionOf(Thing)!.Position.Y, tolerance: 0.05);

        _engine.Remove(Support);
        Run(seconds: 3);

        Assert.Equal(0.2, _engine.MotionOf(Thing)!.Position.Y, tolerance: 0.05);
    }

    [Fact]
    public void The_first_thing_on_a_line_is_found_unless_it_is_ignored()
    {
        WorldPosition above = new(0, 20, 0);
        WorldPosition below = new(0, -5, 0);
        _engine.Place(Support, Cube(), new WorldPosition(0, 4, 0), Quaternion.Identity);
        _engine.Drop(Thing, Cube(), BodyMotion.Still(new WorldPosition(0, 9, 0), Quaternion.Identity));

        Assert.Equal(Thing, _engine.FindObstacle(above, below, ignored: Support)!.Entity);
        Obstacle second = _engine.FindObstacle(above, below, ignored: Thing)!;
        Assert.Equal(Support, second.Entity);
        Assert.Equal(4.5, second.Place.Y, tolerance: 0.01);

        _engine.Remove(Support);
        Assert.Null(_engine.FindObstacle(above, below, ignored: Thing)!.Entity);
        Assert.Null(_engine.FindObstacle(above, new WorldPosition(0, 15, 0), ignored: Thing));
    }

    [Fact]
    public void Things_spin_no_faster_than_in_the_game()
    {
        BodyMotion spinning = new(new WorldPosition(0, 50, 0), Quaternion.Identity, Vector3.Zero, new Vector3(0, 30, 0), IsAtRest: false);
        _engine.Drop(Thing, Cube(), spinning);

        Assert.Equal(7, Run(seconds: 0.1)!.Spin.Y, tolerance: 0.1);
    }

    [Fact]
    public void A_pole_that_is_nearly_in_balance_topples()
    {
        BodyModel pole = new("pole", Mass: 1, Drag: 0, Friction: 0.6f, [Part(CollisionShape.Capsule, new Vector3(0, 4, 0), new Vector3(1, 8, 1))]);
        Quaternion almostUpright = Quaternion.CreateFromAxisAngle(Vector3.UnitX, 0.002f);

        _engine.Drop(Thing, pole, BodyMotion.Still(WorldPosition.Origin, almostUpright));

        Vector3 top = Vector3.Transform(Vector3.UnitY, Run(seconds: 10)!.Rotation);
        Assert.True(top.Y < 0.2, $"It still points up: {top}");
    }

    [Fact]
    public void Slippery_things_slide_further()
    {
        Assert.True(DistanceSlid(friction: 0.1f) > 2 * DistanceSlid(friction: 0.6f));
    }

    [Fact]
    public void A_removed_thing_is_forgotten()
    {
        _engine.Drop(Thing, Cube(), BodyMotion.Still(WorldPosition.Origin, Quaternion.Identity));

        _engine.Remove(Thing);

        Assert.Null(_engine.MotionOf(Thing));
        Assert.Empty(_engine.Advance(Step));
    }

    private static BodyModel Cube() => new("cube", Mass: 1, Drag: 0, Friction: 0.6f, [Part(CollisionShape.Box, Vector3.Zero, Vector3.One)]);

    private static CollisionPart Part(CollisionShape shape, Vector3 position, Vector3 size) => new(shape, position, Quaternion.Identity, size);

    private double DistanceSlid(float friction)
    {
        _engine.Remove(Thing);
        BodyMotion sliding = new(new WorldPosition(0, 0.5, 0), Quaternion.Identity, new Vector3(3, 0, 0), Vector3.Zero, IsAtRest: false);
        _engine.Drop(Thing, Cube() with { Friction = friction }, sliding);
        return Run(seconds: 3)!.Position.X;
    }

    private BodyMotion? Run(double seconds)
    {
        BodyMotion? last = null;
        for (TimeSpan passed = TimeSpan.Zero; passed < TimeSpan.FromSeconds(seconds); passed += Step)
        {
            last = _engine.Advance(Step).GetValueOrDefault(Thing) ?? last;
        }

        return last;
    }
}
