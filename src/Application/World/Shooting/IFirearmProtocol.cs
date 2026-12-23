using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Shooting;

public interface IFirearmProtocol
{
    /// <summary>How often the player fired.</summary>
    int CountShots(ComponentPayload update);

    IReadOnlyList<BulletImpact> ReadImpacts(ComponentPayload update);

    /// <summary>Tells how many bullets the player has, or null when the player does not hold a firearm.</summary>
    ComponentPayload DescribeAmmunition(int? bullets);

    /// <summary>Shows the hit to the players who did not shoot.</summary>
    ComponentPayload ShowImpact(PlayerEntity shooter, BulletImpact impact);

    /// <summary>Lets the player who was hit feel it.</summary>
    ComponentPayload ShowWound(PlayerEntity shooter, BulletImpact impact, int damage);
}
