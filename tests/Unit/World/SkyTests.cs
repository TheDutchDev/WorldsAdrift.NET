using System.Numerics;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Weather;

namespace WorldsAdrift.Unit.World;

public sealed class SkyTests
{
    private static readonly WorldPosition South = new(0, 0, -5000);
    private static readonly WorldPosition North = new(0, 0, 5000);

    [Theory]
    [InlineData(0, 1)]
    [InlineData(200, 1)]
    [InlineData(300, 0.5f)]
    [InlineData(401, 0)]
    public void A_wall_is_weaker_at_its_sides(float distance, float intensity) =>
        Assert.Equal(intensity, WeatherWall.IntensityAt(distance), tolerance: 0.001f);

    [Fact]
    public void A_wind_rift_blows_away_from_its_middle()
    {
        Sky sky = SkyWith(WallKind.WindRift);

        Assert.True(sky.AirAt(new WorldPosition(100, 50, 0), Vector3.Zero).Stream is { X: > 0, Y: < 0 });
        Assert.True(sky.AirAt(new WorldPosition(-100, 50, 0), Vector3.Zero).Stream.X < 0);
    }

    [Fact]
    public void A_storm_blows_along_the_wall_and_has_lightning()
    {
        Air air = SkyWith(WallKind.StormRift).AirAt(new WorldPosition(100, 50, 0), Vector3.UnitX);

        Assert.True(air.Stream.Z > 0);
        Assert.Equal(0, air.Stream.X);
        Assert.True(air.Squall!.HasLightning);
    }

    [Fact]
    public void An_ordinary_wind_only_fills_the_sails()
    {
        Air air = SkyWith(WallKind.StormRift).AirAt(new WorldPosition(900, 50, 0), Vector3.UnitX);

        Assert.Equal(Air.Breezy(Vector3.UnitX), air);
    }

    [Fact]
    public void Nobody_can_leave_the_world()
    {
        Sky sky = new(new FakeWorldAtlas());

        Assert.True(sky.AirAt(new WorldPosition(9_900, 0, 0), Vector3.Zero).Stream.X < 0);
        Assert.True(sky.AirAt(new WorldPosition(0, 0, -9_900), Vector3.Zero).Stream.Z > 0);
        Assert.True(sky.AirAt(new WorldPosition(0, 1_000, 0), Vector3.Zero).Stream.Y < 0);
    }

    private static Sky SkyWith(WallKind kind)
    {
        FakeWorldAtlas atlas = new();
        atlas.Walls.Add(new WeatherWall(kind, South, North));
        return new Sky(atlas);
    }
}
