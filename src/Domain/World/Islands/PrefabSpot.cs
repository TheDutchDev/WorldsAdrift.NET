using System.Numerics;

namespace WorldsAdrift.Domain.World.Islands;

/// <param name="Prefab">Which of several similar things belongs here.</param>
/// <param name="Position">Where it stands.</param>
/// <param name="Rotation">How it is turned.</param>
public sealed record PrefabSpot(string Prefab, WorldPosition Position, Quaternion Rotation) : Spot(Position, Rotation);
