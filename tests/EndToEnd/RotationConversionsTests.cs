using WorldsAdrift.GameSchema;
using Rotation = System.Numerics.Quaternion;

namespace WorldsAdrift.EndToEnd;

public sealed class RotationConversionsTests
{
    [Theory]
    [InlineData(0, 0, 0)]
    [InlineData(1, 0, 0)]
    [InlineData(3, 0, 0)]
    [InlineData(0.4f, 1.2f, -2)]
    [InlineData(-2.5f, -0.3f, 0.9f)]
    public void A_packed_rotation_stays_nearly_the_same(float yaw, float pitch, float roll)
    {
        Rotation rotation = Rotation.CreateFromYawPitchRoll(yaw, pitch, roll);

        Rotation unpacked = rotation.ToPacked().ToRotation();

        Assert.True(Math.Abs(Rotation.Dot(rotation, unpacked)) > 0.9999f);
    }
}
