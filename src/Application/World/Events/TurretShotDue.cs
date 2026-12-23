using WorldsAdrift.Domain.World.Turrets;

namespace WorldsAdrift.Application.World.Events;

/// <summary>The next projectile of a shot leaves the turret.</summary>
/// <param name="Turret">Who fires.</param>
/// <param name="Index">Which projectile it is.</param>
public sealed record TurretShotDue(TurretEntity Turret, int Index);
