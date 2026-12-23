using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Weather;

namespace WorldsAdrift.Application.World.Islands;

public interface IIslandProtocol
{
    /// <summary>Tells which databanks and revival chambers there are, and whose tower.</summary>
    IReadOnlyList<ComponentPayload> Describe(IslandEntity island);

    /// <summary>Tells when lightning strikes from below, and for how long.</summary>
    ComponentPayload DescribeStorm(Understorm storm);

    /// <summary>Tells which databanks the player already knows.</summary>
    ComponentPayload DescribeDatabanks(PlayerEntity player);
}
