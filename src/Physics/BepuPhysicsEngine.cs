using System.Numerics;
using BepuPhysics;
using BepuPhysics.Collidables;
using BepuUtilities.Memory;
using WorldsAdrift.Application.World.Physics;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Physics;

namespace WorldsAdrift.Physics;

/// <summary>Runs the physics of the world inside the server. Only used while handling world events, which happens one at a time.</summary>
public sealed class BepuPhysicsEngine : IPhysicsEngine, IDisposable
{
    /// <summary>Low enough that a tree that is cut through does not fall asleep before it starts to topple.</summary>
    private const float SleepSpeedSquared = 0.001f;
    private const int SolverIterations = 8;

    /// <summary>Unity uses this when a game does not choose one.</summary>
    private const float GroundFriction = 0.6f;

    /// <summary>In radians per second. Unity's default, which keeps round things from racing down a slope.</summary>
    private const float FastestSpin = 7;

    /// <summary>The game calculates in steps of this length.</summary>
    private static readonly TimeSpan StepLength = TimeSpan.FromMilliseconds(20);

    /// <summary>After a hitch, time is lost instead of made up for, as in the game.</summary>
    private static readonly TimeSpan LongestAdvance = TimeSpan.FromMilliseconds(250);

    private readonly BufferPool _pool = new();
    private readonly CollidableProperty<float> _frictions;
    private readonly Simulation _simulation;
    private readonly ShapeFactory _shapes;
    private readonly Dictionary<EntityId, MovingBody> _moving = [];
    private readonly Dictionary<EntityId, StandingBody> _standing = [];
    private TimeSpan _ahead;

    public BepuPhysicsEngine()
    {
        _frictions = new CollidableProperty<float>(_pool);
        _simulation = Simulation.Create(_pool, new ContactRules(_frictions), default(Gravity), new SolveDescription(SolverIterations, substepCount: 1));
        _shapes = new ShapeFactory(_simulation, _pool);
    }

    public void AddGround(IReadOnlyList<Vector3> corners, WorldPosition position)
    {
        if (corners.Count > 0)
        {
            AddStatic(position, Quaternion.Identity, _shapes.CreateGround(corners), GroundFriction);
        }
    }

    public void Place(EntityId id, BodyModel body, WorldPosition position, Quaternion rotation)
    {
        Remove(id);
        if (body.Parts.Count > 0)
        {
            TypedIndex shape = _shapes.CreateStanding(body);
            _standing[id] = new StandingBody(AddStatic(position, rotation, shape, body.Friction), shape);
        }
    }

    public void Drop(EntityId id, BodyModel body, BodyMotion motion)
    {
        Remove(id);
        TypedIndex shape = _shapes.CreateMoving(body, out BodyInertia inertia, out Vector3 centre);
        RigidPose pose = new(motion.Position - WorldPosition.Origin + Vector3.Transform(centre, motion.Rotation), motion.Rotation);
        BodyHandle handle = _simulation.Bodies.Add(BodyDescription.CreateDynamic(
            pose, new BodyVelocity(motion.Velocity, motion.Spin), inertia, shape, SleepSpeedSquared));
        _frictions.Allocate(handle) = body.Friction;
        _moving[id] = new MovingBody(handle, shape, centre, body.Drag, body.SpinDrag);
    }

    public void Push(EntityId id, Push push)
    {
        if (_moving.TryGetValue(id, out MovingBody? body))
        {
            body.Push = push;
            _simulation.Awakener.AwakenBody(body.Handle);
        }
    }

    public void Kick(EntityId id, Vector3 impulse, WorldPosition place)
    {
        if (_moving.TryGetValue(id, out MovingBody? body) && impulse != Vector3.Zero)
        {
            _simulation.Awakener.AwakenBody(body.Handle);
            BodyReference reference = _simulation.Bodies[body.Handle];
            reference.ApplyImpulse(impulse, place - WorldPosition.Origin - reference.Pose.Position);
        }
    }

    public void Remove(EntityId id)
    {
        if (_moving.Remove(id, out MovingBody? moving))
        {
            _simulation.Bodies.Remove(moving.Handle);
            _simulation.Shapes.RecursivelyRemoveAndDispose(moving.Shape, _pool);
        }
        else if (_standing.Remove(id, out StandingBody? standing))
        {
            _simulation.Statics.Remove(standing.Handle);
            _simulation.Shapes.RecursivelyRemoveAndDispose(standing.Shape, _pool);
        }
    }

    public BodyMotion? MotionOf(EntityId id) => _moving.TryGetValue(id, out MovingBody? body) ? MotionOf(body) : null;

    public bool IsBlocked(WorldPosition from, WorldPosition to)
    {
        ObstacleSearch search = default;
        _simulation.RayCast(from - WorldPosition.Origin, to - from, maximumT: 1, ref search);
        return search.IsBlocked;
    }

    public Obstacle? FindObstacle(WorldPosition from, WorldPosition to, EntityId ignored)
    {
        if (from == to)
        {
            return null;
        }

        FirstHitSearch search = new(CollidableOf(ignored));
        _simulation.RayCast(from - WorldPosition.Origin, to - from, maximumT: 1, ref search);
        return search.Hit is { } hit ? new Obstacle(OwnerOf(hit), from + ((to - from) * search.Share)) : null;
    }

    public IReadOnlyDictionary<EntityId, BodyMotion> Advance(TimeSpan time)
    {
        _ahead += time < LongestAdvance ? time : LongestAdvance;
        for (; _ahead >= StepLength; _ahead -= StepLength)
        {
            Step((float)StepLength.TotalSeconds);
        }

        return _moving.Where(body => HasMoved(body.Value)).ToDictionary(body => body.Key, body => MotionOf(body.Value));
    }

    public void Dispose()
    {
        _simulation.Dispose();
        _pool.Clear();
    }

    private CollidableReference? CollidableOf(EntityId id)
    {
        if (_moving.TryGetValue(id, out MovingBody? moving))
        {
            return new CollidableReference(CollidableMobility.Dynamic, moving.Handle);
        }

        return _standing.TryGetValue(id, out StandingBody? standing) ? new CollidableReference(standing.Handle) : null;
    }

    /// <summary>Returns null for ground.</summary>
    private EntityId? OwnerOf(CollidableReference collidable) => collidable.Mobility == CollidableMobility.Static
        ? IdOf(_standing, body => body.Handle == collidable.StaticHandle)
        : IdOf(_moving, body => body.Handle == collidable.BodyHandle);

    private static EntityId? IdOf<TBody>(Dictionary<EntityId, TBody> bodies, Func<TBody, bool> isMeant) =>
        bodies.Where(body => isMeant(body.Value)).Select(body => (EntityId?)body.Key).FirstOrDefault();

    private StaticHandle AddStatic(WorldPosition position, Quaternion rotation, TypedIndex shape, float friction)
    {
        StaticHandle handle = _simulation.Statics.Add(new StaticDescription(position - WorldPosition.Origin, rotation, shape));
        _frictions.Allocate(handle) = friction;
        return handle;
    }

    private void Step(float seconds)
    {
        if (_simulation.Bodies.ActiveSet.Count == 0)
        {
            return;
        }

        foreach (MovingBody body in _moving.Values)
        {
            SlowDown(body, seconds);
            ApplyPush(body, seconds);
        }

        _simulation.Timestep(seconds);
    }

    private void SlowDown(MovingBody body, float seconds)
    {
        BodyReference reference = _simulation.Bodies[body.Handle];
        if (reference.Awake)
        {
            Vector3 spin = reference.Velocity.Angular * (1 - (body.SpinDrag * seconds));
            reference.Velocity.Angular = spin * MathF.Min(1, FastestSpin / MathF.Max(spin.Length(), FastestSpin));
            reference.Velocity.Linear *= 1 - (body.Drag * seconds);
        }
    }

    private void ApplyPush(MovingBody body, float seconds)
    {
        if (body.Push != default)
        {
            BodyReference reference = _simulation.Bodies[body.Handle];
            reference.ApplyLinearImpulse(body.Push.Force * seconds);
            reference.ApplyAngularImpulse(body.Push.Torque * seconds);
        }
    }

    /// <summary>Something that falls asleep is reported once more.</summary>
    private bool HasMoved(MovingBody body)
    {
        bool wasAtRest = body.IsAtRest;
        body.IsAtRest = !_simulation.Bodies[body.Handle].Awake;
        return !body.IsAtRest || !wasAtRest;
    }

    private BodyMotion MotionOf(MovingBody body)
    {
        BodyReference reference = _simulation.Bodies[body.Handle];
        Vector3 origin = reference.Pose.Position - Vector3.Transform(body.Centre, reference.Pose.Orientation);
        return new BodyMotion(
            WorldPosition.Origin + origin,
            reference.Pose.Orientation,
            reference.Velocity.Linear,
            reference.Velocity.Angular,
            !reference.Awake);
    }
}
