using WorldsAdrift.Domain.World.Islands;

namespace WorldsAdrift.Application.World.Islands;

public interface IIslandLayouts
{
    /// <summary>Returns what belongs on an island, seen from the island. The answer is always the same.</summary>
    IslandLayout For(Island island, IslandSurface surface);
}
