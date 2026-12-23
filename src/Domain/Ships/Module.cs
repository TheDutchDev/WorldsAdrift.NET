using WorldsAdrift.Domain.World.Physics;

namespace WorldsAdrift.Domain.Ships;

/// <summary>A piece of an engine, wing or gun.</summary>
/// <param name="Id">What designs call it.</param>
/// <param name="Shape">What it looks like to other things. Empty when nothing touches it.</param>
/// <param name="Mounts">Where other modules go.</param>
public sealed record Module(string Id, IReadOnlyList<CollisionPart> Shape, IReadOnlyList<ModuleMount> Mounts);
