using System.Runtime.InteropServices;
using Improbable.Worker.Internal;
using static Improbable.Worker.Internal.ComponentProtocol;

namespace WorldsAdrift.GameSchema;

/// <summary>Reads and writes component values with the game's own serializers.</summary>
internal static unsafe class ComponentCodec
{
    public static byte[] SerializeSnapshot(uint component, object data) => Serialize(component, ClientObjectType.Snapshot, data);

    public static byte[] SerializeUpdate(uint component, object update) => Serialize(component, ClientObjectType.Update, update);

    public static byte[] SerializeRequest(uint component, object command) => Serialize(component, ClientObjectType.Request, command);

    public static byte[] SerializeResponse(uint component, object command) => Serialize(component, ClientObjectType.Response, command);

    private static byte[] Serialize(uint component, ClientObjectType type, object value)
    {
        var serialize = Marshal.GetDelegateForFunctionPointer<ClientSerialize>(VtableOf(component).Serialize);
        ClientObject source = new() { Reference = ClientObjects.Instance.CreateReference(value) };
        byte* buffer = null;
        try
        {
            uint length;
            serialize(component, (byte)type, &source, &buffer, &length);
            if (buffer is null)
            {
                throw new InvalidDataException($"The game could not serialize component {component}.");
            }

            return new ReadOnlySpan<byte>(buffer, checked((int)length)).ToArray();
        }
        finally
        {
            ClientObjects.Instance.DestroyReference(source.Reference);
            ClientObjects.BufferFree(buffer);
        }
    }

    public static object DeserializeUpdate(uint component, byte[] bytes) => Deserialize(component, ClientObjectType.Update, bytes);

    public static object DeserializeSnapshot(uint component, byte[] bytes) => Deserialize(component, ClientObjectType.Snapshot, bytes);

    public static object DeserializeRequest(uint component, byte[] bytes) => Deserialize(component, ClientObjectType.Request, bytes);

    private static object Deserialize(uint component, ClientObjectType type, byte[] bytes)
    {
        var deserialize = Marshal.GetDelegateForFunctionPointer<ClientDeserialize>(VtableOf(component).Deserialize);
        ClientObject* result = null;
        fixed (byte* buffer = bytes.Length == 0 ? new byte[1] : bytes)
        {
            if (!deserialize(component, (byte)type, buffer, (uint)bytes.Length, &result))
            {
                throw new InvalidDataException($"The game could not read component {component}.");
            }
        }

        try
        {
            return ClientObjects.Instance.Dereference(result->Reference);
        }
        finally
        {
            ClientObjects.ObjectFree(component, (byte)type, result);
        }
    }

    private static ClientComponentVtable VtableOf(uint component) =>
        GameComponents.Find(component)?.Vtable ?? throw new ArgumentOutOfRangeException(nameof(component), component, "Unknown component.");
}
