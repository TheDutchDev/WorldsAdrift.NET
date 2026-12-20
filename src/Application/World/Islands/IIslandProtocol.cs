using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Islands;

public interface IIslandProtocol
{
    /// <summary>Tells which databanks and revival chambers there are.</summary>
    IReadOnlyList<ComponentPayload> Describe(IslandEntity island);

    /// <summary>Tells which databanks the player already knows.</summary>
    ComponentPayload DescribeDatabanks(PlayerEntity player);
}
