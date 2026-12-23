using WorldsAdrift.Application.World.Islands;
using WorldsAdrift.Domain.World.Islands;

namespace WorldsAdrift.Unit.World;

internal sealed class FakeIslandLayouts : IIslandLayouts
{
    /// <summary>What every island looks like.</summary>
    public IslandLayout Layout { get; set; } = IslandLayout.Empty;

    public IslandLayout For(Island island, IslandSurface surface) => Layout;
}
