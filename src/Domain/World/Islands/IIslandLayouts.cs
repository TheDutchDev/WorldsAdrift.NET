namespace WorldsAdrift.Domain.World.Islands;

public interface IIslandLayouts
{
    /// <summary>Returns an empty layout for an island nobody has laid out yet.</summary>
    IslandLayout For(Prefab island);
}
