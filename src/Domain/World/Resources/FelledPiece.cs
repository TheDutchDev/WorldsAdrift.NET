using System.Numerics;

namespace WorldsAdrift.Domain.World.Resources;

/// <summary>A part that has just been cut off a tree.</summary>
public sealed record FelledPiece(int Sections, WorldPosition Position, Quaternion Rotation);
