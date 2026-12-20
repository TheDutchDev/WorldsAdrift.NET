using System.Numerics;

namespace WorldsAdrift.Persistence;

internal sealed record RotationRecord(float X, float Y, float Z, float W)
{
    public static RotationRecord From(Quaternion rotation) => new(rotation.X, rotation.Y, rotation.Z, rotation.W);

    public Quaternion ToQuaternion() => new(X, Y, Z, W);
}
