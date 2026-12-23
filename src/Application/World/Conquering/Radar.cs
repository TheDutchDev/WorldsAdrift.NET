using WorldsAdrift.Application.Social;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Placed;
using WorldsAdrift.Domain.World.Ships;

namespace WorldsAdrift.Application.World.Conquering;

/// <summary>Finds the ships and islands around a tower.</summary>
public sealed class Radar(GameWorld world, SocialService social)
{
    /// <summary>In kilograms. A guess, like the next one.</summary>
    private const float LeastOfMediumShip = 2_000;

    private const float LeastOfHeavyShip = 8_000;

    public IReadOnlyList<RadarEcho> Scan(TowerEntity tower) =>
    [
        .. world.Islands
            .Where(island => IsInRange(tower, island))
            .Select(island => new RadarEcho(
                island.Id, island.Position - tower.Position, EchoKind.Island, island.Tower is { } other ? [other.Claim.AllianceName] : [])),
        .. world.Entities.OfType<ShipEntity>()
            .Where(ship => IsInRange(tower, ship))
            .Select(ship => new RadarEcho(ship.Id, ship.Position - tower.Position, KindOf(ship), OwnersOf(ship))),
    ];

    private static bool IsInRange(TowerEntity tower, WorldEntity entity) =>
        tower.Position.HorizontalDistanceTo(entity.Position) <= TowerEntity.Range;

    private static EchoKind KindOf(ShipEntity ship) => ship.Mass switch
    {
        >= LeastOfHeavyShip => EchoKind.HeavyShip,
        >= LeastOfMediumShip => EchoKind.MediumShip,
        _ => EchoKind.LightShip,
    };

    /// <summary>The alliances of everyone who comes back to life on the ship.</summary>
    private IReadOnlyList<string> OwnersOf(ShipEntity ship) =>
    [
        .. ship.Parts.OfType<ReviverEntity>()
            .Select(reviver => reviver.Owner is { } owner ? social.AffiliationOf(owner.Character).AllianceName : null)
            .OfType<string>()
            .Distinct(),
    ];
}
