using System.Numerics;
using AssetsTools.NET;
using AssetsTools.NET.Extra;

namespace WorldsAdrift.GameFiles;

/// <summary>Finds out where a part of a prefab is.</summary>
internal sealed class GameObjectPlace(AssetsManager manager, AssetsFileInstance assets)
{
    public Matrix4x4 Of(AssetTypeValueField gameObject)
    {
        AssetTypeValueField components = Follow(gameObject)["m_Component.Array"];
        AssetTypeValueField? transform = components.Children
            .Select(component => manager.GetExtAsset(assets, component["component"]))
            .FirstOrDefault(component => component.info.TypeId == (int)AssetClassID.Transform).baseField;

        Matrix4x4 place = Matrix4x4.Identity;
        for (; transform is not null; transform = ParentOf(transform))
        {
            place *= Matrix4x4.CreateScale(ToVector(transform["m_LocalScale"]))
                * Matrix4x4.CreateFromQuaternion(ToQuaternion(transform["m_LocalRotation"]))
                * Matrix4x4.CreateTranslation(ToVector(transform["m_LocalPosition"]));
        }

        return place;
    }

    private static Vector3 ToVector(AssetTypeValueField field) => new(field["x"].AsFloat, field["y"].AsFloat, field["z"].AsFloat);

    private static Quaternion ToQuaternion(AssetTypeValueField field) =>
        new(field["x"].AsFloat, field["y"].AsFloat, field["z"].AsFloat, field["w"].AsFloat);

    private AssetTypeValueField? ParentOf(AssetTypeValueField transform) =>
        transform["m_Father"]["m_PathID"].AsLong == 0 ? null : Follow(transform["m_Father"]);

    private AssetTypeValueField Follow(AssetTypeValueField pointer) => manager.GetExtAsset(assets, pointer).baseField;
}
