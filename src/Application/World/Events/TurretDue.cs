using WorldsAdrift.Domain.World.Turrets;

namespace WorldsAdrift.Application.World.Events;

/// <summary>A broken turret works again.</summary>
public sealed record TurretDue(TurretEntity Turret);
