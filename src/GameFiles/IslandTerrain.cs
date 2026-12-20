using System.Numerics;
using AssetsTools.NET;
using AssetsTools.NET.Extra;
using WorldsAdrift.Application.World.Physics;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.GameFiles;

/// <summary>Reads the ground of an island from the game's own files.</summary>
/// <param name="gameDirectory">The folder that holds UnityClient@Windows.exe.</param>
public sealed class IslandTerrain(string gameDirectory) : IIslandTerrain
{
    public IReadOnlyList<Vector3> TrianglesOf(Prefab island)
    {
        string file = Path.Combine(gameDirectory, "Assets", "unity", $"{island.Name.ToLowerInvariant()}_unityclient");
        AssetsManager manager = new();
        try
        {
            AssetsFileInstance assets = manager.LoadAssetsFileFromBundle(manager.LoadBundleFile(file, unpackIfPacked: true), index: 0);
            return
            [
                .. assets.file.GetAssetsOfType(AssetClassID.MeshCollider)
                    .Select(collider => manager.GetBaseField(assets, collider))
                    .SelectMany(collider => TrianglesOf(manager, assets, collider)),
            ];
        }
        finally
        {
            manager.UnloadAll();
        }
    }

    private static IEnumerable<Vector3> TrianglesOf(AssetsManager manager, AssetsFileInstance assets, AssetTypeValueField collider)
    {
        Matrix4x4 place = new GameObjectPlace(manager, assets).Of(collider["m_GameObject"]);
        GameMesh mesh = new(manager.GetExtAsset(assets, collider["m_Mesh"]).baseField);
        return mesh.Corners().Select(corner => Vector3.Transform(corner, place));
    }
}
