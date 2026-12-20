using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Islands;

namespace WorldsAdrift.Application.World.Physics;

public interface IIslandTerrain
{
    IslandSurface SurfaceOf(Prefab island);
}
