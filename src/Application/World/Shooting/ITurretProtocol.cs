using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Turrets;

namespace WorldsAdrift.Application.World.Shooting;

/// <summary>Shows what turrets do.</summary>
public interface ITurretProtocol
{
    /// <summary>Tells what a turret begins to do.</summary>
    ComponentPayload DescribeMood(TurretEntity turret);

    ComponentPayload DescribeAim(TurretEntity turret);

    ComponentPayload DescribeShot(TurretEntity turret);
}
