using System.Numerics;
using WorldsAdrift.Application.World.Physics;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Physics;

namespace WorldsAdrift.Unit.World;

internal sealed class FakePhysicsEngine : IPhysicsEngine
{
    public Dictionary<EntityId, BodyModel> Standing { get; } = [];

    public Dictionary<EntityId, BodyModel> Falling { get; } = [];

    public bool IsEverythingBlocked { get; set; }

    /// <summary>What a projectile meets.</summary>
    public Obstacle? Obstacle { get; set; }

    /// <summary>What the next step moves.</summary>
    public Dictionary<EntityId, BodyMotion> Moved { get; } = [];

    public void AddGround(IReadOnlyList<Vector3> corners, WorldPosition position)
    {
    }

    public void Place(EntityId id, BodyModel body, WorldPosition position, Quaternion rotation) => Standing[id] = body;

    public void Drop(EntityId id, BodyModel body, BodyMotion motion) => Falling[id] = body;

    public void Remove(EntityId id)
    {
        Standing.Remove(id);
        Falling.Remove(id);
    }

    public Dictionary<EntityId, Push> Pushed { get; } = [];

    public void Push(EntityId id, Push push) => Pushed[id] = push;

    public Dictionary<EntityId, Vector3> Kicked { get; } = [];

    public void Kick(EntityId id, Vector3 impulse, WorldPosition place) => Kicked[id] = impulse;

    public bool IsBlocked(WorldPosition from, WorldPosition to) => IsEverythingBlocked;

    public Obstacle? FindObstacle(WorldPosition from, WorldPosition to, EntityId ignored) => Obstacle;

    public BodyMotion? MotionOf(EntityId id) => Moved.TryGetValue(id, out BodyMotion? motion) ? motion : null;

    public IReadOnlyDictionary<EntityId, BodyMotion> Advance(TimeSpan time) => Moved;
}
