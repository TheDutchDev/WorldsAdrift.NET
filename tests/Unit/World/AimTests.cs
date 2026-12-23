using System.Numerics;
using WorldsAdrift.Domain.World.Projectiles;

namespace WorldsAdrift.Unit.World;

public sealed class AimTests
{
    [Theory]
    [InlineData(0, 0, 1, 0, 0)]
    [InlineData(1, 0, 0, 90, 0)]
    [InlineData(0, 0.5f, 0.8660254f, 0, -30)]
    public void Turning_to_the_right_and_down_is_positive(float x, float y, float z, float yaw, float pitch)
    {
        Aim aim = Aim.Along(new Vector3(x, y, z), widestYaw: null);

        Assert.Equal(yaw, aim.Yaw, tolerance: 0.01);
        Assert.Equal(pitch, aim.Pitch, tolerance: 0.01);
        Assert.True((aim.Direction - new Vector3(x, y, z)).Length() < 0.001f);
    }

    [Fact]
    public void Turning_takes_the_shortest_way()
    {
        Aim aim = new Aim(170, 0).TurnTo(new Aim(-170, 10), share: 0.5f);

        Assert.Equal(180, aim.Yaw, tolerance: 0.01);
        Assert.Equal(5, aim.Pitch, tolerance: 0.01);
    }

    [Fact]
    public void A_gun_that_cannot_turn_all_the_way_stops_at_its_limit()
    {
        Aim aim = Aim.Along(Vector3.Normalize(new Vector3(1, 9, 0)), widestYaw: 40);

        Assert.Equal(new Aim(40, -45), aim);
    }
}
