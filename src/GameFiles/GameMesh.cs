using System.Numerics;
using System.Runtime.InteropServices;
using AssetsTools.NET;

namespace WorldsAdrift.GameFiles;

/// <summary>The triangles of a mesh, as Unity 5 stores them: all properties of a vertex together, and 16 bits for every index.</summary>
internal sealed class GameMesh(AssetTypeValueField mesh)
{
    private const int FloatFormat = 0;

    public IEnumerable<Vector3> Corners()
    {
        AssetTypeValueField vertices = mesh["m_VertexData"];
        AssetTypeValueField position = vertices["m_Channels.Array"][0];
        if (position["format"].AsInt != FloatFormat || position["stream"].AsInt != 0)
        {
            throw new NotSupportedException($"The mesh '{mesh["m_Name"].AsString}' is stored in an unknown way.");
        }

        byte[] data = vertices["m_DataSize"].AsByteArray;
        int stride = data.Length / (int)vertices["m_VertexCount"].AsUInt;
        int offset = position["offset"].AsInt;
        ushort[] indices = MemoryMarshal.Cast<byte, ushort>(mesh["m_IndexBuffer.Array"].AsByteArray).ToArray();
        return indices.Select(index => MemoryMarshal.Read<Vector3>(data.AsSpan((index * stride) + offset)));
    }
}
