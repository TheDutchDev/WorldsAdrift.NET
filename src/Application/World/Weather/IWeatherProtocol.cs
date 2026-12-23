using System.Numerics;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Weather;

namespace WorldsAdrift.Application.World.Weather;

public interface IWeatherProtocol
{
    ComponentPayload Describe(Breeze breeze);

    /// <summary>Lets lightning flash near a ship.</summary>
    /// <param name="origin">Where it begins.</param>
    /// <param name="bolt">Where it goes from there.</param>
    /// <param name="struck">What it hits.</param>
    ComponentPayload DescribeBolt(WorldPosition origin, Vector3 bolt, WorldEntity struck);

    /// <summary>Lets something sound as if lightning struck it.</summary>
    ComponentPayload DescribeImpact();
}
