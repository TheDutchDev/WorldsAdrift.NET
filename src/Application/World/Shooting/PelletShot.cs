using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Shooting;

/// <summary>A shot with a swivel gun, as the gunner's client saw it.</summary>
/// <param name="Hits">The pellets that harm what they hit.</param>
public sealed record PelletShot(EntityId Gun, IReadOnlyList<BulletImpact> Hits);
