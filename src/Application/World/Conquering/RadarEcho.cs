using System.Numerics;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Conquering;

/// <summary>Something that a radar found.</summary>
/// <param name="Entity">What it is.</param>
/// <param name="Distance">Where it is, seen from the radar.</param>
/// <param name="Kind">What it looks like.</param>
/// <param name="Alliances">The names of those it belongs to.</param>
public sealed record RadarEcho(EntityId Entity, Vector3 Distance, EchoKind Kind, IReadOnlyList<string> Alliances);
