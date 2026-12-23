using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Shooting;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Projectiles;
using WorldsAdrift.Domain.World.Ships.Guns;

namespace WorldsAdrift.Unit.World;

internal sealed class FakeGunProtocol : IGunProtocol
{
    /// <summary>What the next update does.</summary>
    public GunnerInput Input { get; set; } = new(Target: null, Fires: false);

    public PelletShot? Shot { get; set; }

    /// <summary>The gun that the player was told to fire.</summary>
    public GunEntity? Manned { get; private set; }

    public List<Strike> Strikes { get; } = [];

    public GunnerInput ReadInput(ComponentPayload update) => Input;

    public IReadOnlyList<PelletShot> ReadPellets(ComponentPayload update) => Shot is { } shot ? [shot] : [];

    public ComponentPayload DescribeGunner(GunEntity? gun)
    {
        Manned = gun;
        return new ComponentPayload(new ComponentId(1110), []);
    }

    public ComponentPayload DescribeAim(GunEntity gun) => new(new ComponentId(1122), []);

    public IReadOnlyList<ComponentPayload> DescribeHeat(GunEntity gun) => [new(new ComponentId(1252), [])];

    public ComponentPayload DescribeShot(CannonEntity cannon, DateTimeOffset moment) => new(new ComponentId(1089), []);

    public IReadOnlyList<ComponentPayload> DescribeExplosion(IExplosive explosive, Strike strike)
    {
        Strikes.Add(strike);
        return [new(new ComponentId(1090), [])];
    }
}
