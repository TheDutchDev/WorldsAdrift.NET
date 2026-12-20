using System.Numerics;
using System.Text.Json;
using AssetsTools.NET;
using AssetsTools.NET.Extra;
using WorldsAdrift.Application.World.Physics;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Islands;

namespace WorldsAdrift.GameFiles;

/// <summary>Reads the shape of an island from the game's own files.</summary>
/// <param name="gameDirectory">The folder that holds UnityClient@Windows.exe.</param>
public sealed class IslandTerrain(string gameDirectory) : IIslandTerrain
{
    /// <summary>The names of the lists of what stands on the island.</summary>
    private static readonly string[] PropLists = ["static_objects", "small_static_objects"];

    private static readonly JsonSerializerOptions Format = new(JsonSerializerDefaults.Web) { IncludeFields = true };

    public IslandSurface SurfaceOf(Prefab island)
    {
        string file = Path.Combine(gameDirectory, "Assets", "unity", $"{island.Name.ToLowerInvariant()}_unityclient");
        AssetsManager manager = new();
        try
        {
            AssetsFileInstance assets = manager.LoadAssetsFileFromBundle(manager.LoadBundleFile(file, unpackIfPacked: true), index: 0);
            return new IslandSurface(
                [
                    .. assets.file.GetAssetsOfType(AssetClassID.MeshCollider)
                        .Select(collider => manager.GetBaseField(assets, collider))
                        .SelectMany(collider => TrianglesOf(manager, assets, collider)),
                ],
                [
                    .. assets.file.GetAssetsOfType(AssetClassID.TextAsset)
                        .Select(text => manager.GetBaseField(assets, text))
                        .Where(text => PropLists.Contains(text["m_Name"].AsString))
                        .SelectMany(text => PropsIn(text["m_Script"].AsString)),
                ]);
        }
        finally
        {
            manager.UnloadAll();
        }
    }

    private static IEnumerable<Vector3> PropsIn(string list) =>
        (JsonSerializer.Deserialize<IReadOnlyList<PropRecord?>>(list, Format) ?? []).OfType<PropRecord>().Select(prop => prop.Pos);

    private static IEnumerable<Vector3> TrianglesOf(AssetsManager manager, AssetsFileInstance assets, AssetTypeValueField collider)
    {
        Matrix4x4 place = new GameObjectPlace(manager, assets).Of(collider["m_GameObject"]);
        GameMesh mesh = new(manager.GetExtAsset(assets, collider["m_Mesh"]).baseField);
        return mesh.Corners().Select(corner => Vector3.Transform(corner, place));
    }
}
