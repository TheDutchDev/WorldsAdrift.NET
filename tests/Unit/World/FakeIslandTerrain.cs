using WorldsAdrift.Application.World.Physics;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Islands;

namespace WorldsAdrift.Unit.World;

internal sealed class FakeIslandTerrain : IIslandTerrain
{
    public IslandSurface SurfaceOf(Prefab island) => new([], []);
}
