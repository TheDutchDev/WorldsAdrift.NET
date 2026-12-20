using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Shooting;

/// <param name="Place">Where it was hit, seen from the target.</param>
/// <param name="DamageMultiplier">Some parts of a body are more vulnerable than others.</param>
public sealed record BulletImpact(EntityId Target, LocalPlace Place, float DamageMultiplier);
