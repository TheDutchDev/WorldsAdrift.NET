using Bossa.Travellers.Items;
using Bossa.Travellers.Math;
using Bossa.Travellers.Motion;
using Bossa.Travellers.Player;
using Bossa.Travellers.Shooting;
using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Shooting;
using WorldsAdrift.Domain.World;
using ShotEntityEvent = Bossa.Travellers.Shooting.ShotEntityEvent;

namespace WorldsAdrift.GameSchema;

internal sealed class FirearmProtocol : IFirearmProtocol
{
    public int CountShots(ComponentPayload update) =>
        ((PistolState.Update)ComponentCodec.DeserializeUpdate(update.Id.Value, update.Data)).fired.Count;

    public IReadOnlyList<BulletImpact> ReadImpacts(ComponentPayload update)
    {
        var shots = (ShotValidationRequestState.Update)ComponentCodec.DeserializeUpdate(update.Id.Value, update.Data);
        return
        [
            .. shots.request.Select(shot => new BulletImpact(
                shot.impactLocation.target.ToDomain(),
                new LocalPlace(shot.impactLocation.position.ToVector3(), shot.impactLocation.rotation.ToRotation()),
                shot.damageMultiplier)),
        ];
    }

    public ComponentPayload DescribeAmmunition(int? bullets) => Payload.Of(new PlayerPistolState.Update()
        .SetWeaponId(bullets is null ? RangedWeaponTypes.Undefined : RangedWeaponTypes.Pistol)
        .SetAmmo(bullets ?? 0));

    public ComponentPayload ShowImpact(PlayerEntity shooter, BulletImpact impact) =>
        Payload.Of(new PlayerPistolState.Update().AddShotEntity(new ShotEntityEvent(shooter.Id.ToGame(), PlaceOf(impact))));

    public ComponentPayload ShowWound(PlayerEntity shooter, BulletImpact impact, int damage) =>
        Payload.Of(new PlayerPistolState.Update().AddShotByEntity(new ShotByEntityEvent(shooter.Id.ToGame(), PlaceOf(impact), damage)));

    private static RelativeLocation PlaceOf(BulletImpact impact) =>
        new(impact.Target.ToGame(), impact.Place.Position.ToGame(), impact.Place.Rotation.ToGame());
}
