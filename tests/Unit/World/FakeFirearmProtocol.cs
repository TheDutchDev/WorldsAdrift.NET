using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Shooting;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Unit.World;

internal sealed class FakeFirearmProtocol : IFirearmProtocol
{
    public BulletImpact? Impact { get; set; }

    public int CountShots(ComponentPayload update) => 1;

    public IReadOnlyList<BulletImpact> ReadImpacts(ComponentPayload update) => [Impact!];

    public ComponentPayload DescribeAmmunition(int? bullets) => new(new ComponentId(1249), []);

    public ComponentPayload ShowImpact(PlayerEntity shooter, BulletImpact impact) => new(new ComponentId(1249), []);

    public ComponentPayload ShowWound(PlayerEntity shooter, BulletImpact impact, int damage) => new(new ComponentId(1249), []);
}
