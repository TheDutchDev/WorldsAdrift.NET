using WorldsAdrift.Application.World.Shooting;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Events;

/// <summary>A player hit something with a firearm.</summary>
/// <param name="Damage">In points of health.</param>
public sealed record BulletHit(PlayerSession Session, WorldEntity Target, BulletImpact Impact, int Damage);
