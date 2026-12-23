using System.Numerics;
using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Weather;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Weather;

namespace WorldsAdrift.Unit.World;

internal sealed class FakeWeatherProtocol : IWeatherProtocol
{
    public ComponentPayload Describe(Breeze breeze) => new(new ComponentId(8000), []);

    public ComponentPayload DescribeBolt(WorldPosition origin, Vector3 bolt, WorldEntity struck) => new(new ComponentId(1222), []);

    public ComponentPayload DescribeImpact() => new(new ComponentId(1225), []);
}
