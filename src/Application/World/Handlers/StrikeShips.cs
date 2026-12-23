using System.Numerics;
using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Damaging;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Weather;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Ships;
using WorldsAdrift.Domain.World.Weather;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>Lets lightning strike the ships inside of a storm. What is in its way protects what is behind it.</summary>
public sealed class StrikeShips(
    GameWorld world, WorldStage stage, Sky sky, DamageControl damage, IWeatherProtocol protocol, Random random)
    : IEventHandler<SecondPassed>
{
    /// <summary>The chance that a ship is struck in a second. A guess.</summary>
    private const float Chance = 0.35f;

    /// <summary>In points of health. A guess.</summary>
    private const int Damage = 110;

    /// <summary>In metres.</summary>
    private const float ShortestBolt = 300;
    private const float LongestBolt = 600;

    /// <summary>How far from a bolt something still attracts it, in metres.</summary>
    private const float Attraction = 1.5f;

    public void Handle(SecondPassed @event)
    {
        foreach (ShipEntity ship in world.Entities.OfType<ShipEntity>().Where(ship => ship.Dock is null).ToArray())
        {
            if (sky.SquallAt(ship.Position) is { HasLightning: true } && random.NextSingle() < Chance)
            {
                Strike(ship);
            }
        }
    }

    private void Strike(ShipEntity ship)
    {
        WorldEntity[] targets = [ship, .. ship.Parts];
        WorldPosition aim = random.GetItems(targets, 1)[0].Position;
        Vector3 direction = RandomDirection();
        WorldEntity struck = targets.Where(target => IsInTheWay(target)).MaxBy(target => Vector3.Dot(target.Position - aim, -direction))!;
        Vector3 bolt = direction * (ShortestBolt + (random.NextSingle() * (LongestBolt - ShortestBolt)));

        stage.Update(ship, protocol.DescribeBolt(aim + -bolt, bolt, struck));
        stage.Update(struck, protocol.DescribeImpact());
        damage.Harm(struck, Damage);

        bool IsInTheWay(WorldEntity target)
        {
            Vector3 offset = target.Position - aim;
            float ahead = Vector3.Dot(offset, -direction);
            return ahead >= 0 && (offset + (direction * ahead)).Length() < Attraction;
        }
    }

    private Vector3 RandomDirection()
    {
        float height = (random.NextSingle() * 2) - 1;
        (float x, float z) = MathF.SinCos(random.NextSingle() * MathF.Tau);
        float width = MathF.Sqrt(1 - (height * height));
        return new Vector3(x * width, height, z * width);
    }
}
