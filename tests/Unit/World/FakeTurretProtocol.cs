using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Shooting;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Turrets;

namespace WorldsAdrift.Unit.World;

internal sealed class FakeTurretProtocol : ITurretProtocol
{
    public ComponentPayload DescribeMood(TurretEntity turret) => new(new ComponentId(1371), []);

    public ComponentPayload DescribeAim(TurretEntity turret) => new(new ComponentId(1371), []);

    public ComponentPayload DescribeShot(TurretEntity turret) => new(new ComponentId(1374), []);
}
