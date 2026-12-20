using Improbable.Corelibrary.Math;
using Rotation = System.Numerics.Quaternion;

namespace WorldsAdrift.GameSchema;

internal static class RotationConversions
{
    private const uint Identity = 1023;
    private const int BitsPerComponent = 10;
    private const int LargestValue = 1022;

    public static Improbable.Corelib.Math.Quaternion ToGame(this Rotation rotation) => new(rotation.W, rotation.X, rotation.Y, rotation.Z);

    public static Rotation ToRotation(this Improbable.Corelib.Math.Quaternion rotation) => new(rotation.x, rotation.y, rotation.z, rotation.w);

    /// <summary>The client packs a rotation into 32 bits: which component is the largest, and the other three with 10 bits each.</summary>
    public static Quaternion32 ToPacked(this Rotation rotation)
    {
        if (rotation.IsIdentity)
        {
            return new Quaternion32(Identity);
        }

        rotation = Rotation.Normalize(rotation);
        float[] components = [rotation.W, rotation.X, rotation.Y, rotation.Z];
        int largest = Array.IndexOf(components, components.MaxBy(Math.Abs));
        float sign = MathF.Sign(components[largest]);
        uint packed = (uint)largest;
        foreach (float component in components.Where((_, index) => index != largest))
        {
            packed = (packed << BitsPerComponent) | Pack(component * sign);
        }

        return new Quaternion32(packed);
    }

    /// <summary>No component but the largest can exceed the square root of one half. Values are even; an odd one means identity.</summary>
    private static uint Pack(float component) =>
        (uint)MathF.Round(Math.Clamp((component * MathF.Sqrt(2)) + 1, 0, 2) / 2 * (LargestValue / 2)) * 2;
}
