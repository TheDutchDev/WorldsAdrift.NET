using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Islands;

namespace WorldsAdrift.Unit.World;

internal sealed class FakeIslandLayouts : IIslandLayouts
{
    public IslandLayout Layout { get; set; } = IslandLayout.Empty;

    public IslandLayout For(Prefab island) => Layout;
}
