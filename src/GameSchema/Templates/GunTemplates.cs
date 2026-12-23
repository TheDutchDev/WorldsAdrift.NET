using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Projectiles;
using WorldsAdrift.Domain.World.Ships.Guns;
using WorldsAdrift.GameSchema.Items;
using WorldsAdrift.GameSchema.Ships;

namespace WorldsAdrift.GameSchema.Templates;

/// <summary>Guns on ships and what comes out of them.</summary>
internal sealed class GunTemplates : IComponentTemplates
{
    public void AddTo(ComponentTemplateCatalog catalog)
    {
        catalog.Add((GunEntity gun) => ContainerContents.Of(gun));
        catalog.Add((GunEntity gun) => GunProtocol.AimOf(gun));
        catalog.Add((GunEntity gun) => GunProtocol.TemperatureOf(gun));
        catalog.Add((GunEntity gun) => GunProtocol.OverheatingOf(gun));
        catalog.Add((CannonEntity cannon) => GunProtocol.StateOf(cannon));
        catalog.Add((SwivelGunEntity gun) => GunProtocol.StateOf(gun));
        catalog.Add((ProjectileEntity projectile) => GunProtocol.StateOf(projectile));
        catalog.Add((ProjectileEntity projectile) => GunProtocol.ExplosiveOf(projectile));
    }
}
