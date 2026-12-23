using System.Numerics;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Moving;

/// <summary>What a client tells about the place of its player. What stays the same is null.</summary>
public sealed record Movement(WorldPosition? Position, Quaternion? Rotation)
{
    /// <summary>Whether it tells that no ship carries the player along anymore.</summary>
    public bool IsOnItsOwn { get; init; }
}
