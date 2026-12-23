using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Projectiles;
using WorldsAdrift.Domain.World.Ships.Guns;

namespace WorldsAdrift.Application.World.Shooting;

/// <summary>Translates between guns, their projectiles and the game's components.</summary>
public interface IGunProtocol
{
    GunnerInput ReadInput(ComponentPayload update);

    IReadOnlyList<PelletShot> ReadPellets(ComponentPayload update);

    /// <summary>Tells a player which gun they fire, or that they no longer do.</summary>
    ComponentPayload DescribeGunner(GunEntity? gun);

    ComponentPayload DescribeAim(GunEntity gun);

    IReadOnlyList<ComponentPayload> DescribeHeat(GunEntity gun);

    ComponentPayload DescribeShot(CannonEntity cannon, DateTimeOffset moment);

    IReadOnlyList<ComponentPayload> DescribeExplosion(IExplosive explosive, Strike strike);
}
