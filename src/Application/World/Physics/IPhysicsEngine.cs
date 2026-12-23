using System.Numerics;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Physics;

namespace WorldsAdrift.Application.World.Physics;

/// <summary>Calculates how things fall and collide.</summary>
public interface IPhysicsEngine
{
    /// <summary>Adds ground that stays there for good.</summary>
    /// <param name="corners">Three corners for every triangle, seen from its position. From the outside, they go clockwise.</param>
    /// <param name="position">Where it is.</param>
    void AddGround(IReadOnlyList<Vector3> corners, WorldPosition position);

    /// <summary>Puts down something that does not move, or changes its shape.</summary>
    void Place(EntityId id, BodyModel body, WorldPosition position, Quaternion rotation);

    /// <summary>Lets something move from now on, or changes its shape and motion.</summary>
    void Drop(EntityId id, BodyModel body, BodyMotion motion);

    /// <summary>Keeps pushing something that moves, until told otherwise.</summary>
    void Push(EntityId id, Push push);

    /// <summary>Hits something that moves, or that lies still but is loose.</summary>
    /// <param name="impulse">In newton second.</param>
    /// <param name="place">Where it is hit.</param>
    void Kick(EntityId id, Vector3 impulse, WorldPosition place);

    /// <summary>Does nothing when it is not there.</summary>
    void Remove(EntityId id);

    /// <summary>Returns null for something that was not dropped.</summary>
    BodyMotion? MotionOf(EntityId id);

    /// <summary>Whether something stands between two places.</summary>
    bool IsBlocked(WorldPosition from, WorldPosition to);

    /// <summary>Returns the first thing between two places, or null when there is nothing.</summary>
    /// <param name="ignored">What does not count.</param>
    Obstacle? FindObstacle(WorldPosition from, WorldPosition to, EntityId ignored);

    /// <summary>Lets time pass. Returns everything that moved, and what just came to rest.</summary>
    IReadOnlyDictionary<EntityId, BodyMotion> Advance(TimeSpan time);
}
