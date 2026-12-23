using WorldsAdrift.Domain.World.Ships.Guns;

namespace WorldsAdrift.Unit.World;

public sealed class BarrelHeatTests
{
    [Fact]
    public void A_gun_that_is_too_hot_has_to_cool_down_first()
    {
        BarrelHeat heat = new();
        heat.Rise(60);
        Assert.False(heat.IsOverheated);
        heat.Rise(60);
        Assert.True(heat.IsOverheated);
        Assert.Equal(BarrelHeat.Overheated, heat.Temperature);

        Assert.True(heat.Fall(TimeSpan.FromSeconds(1)));
        Assert.True(heat.IsOverheated);

        heat.Fall(TimeSpan.FromSeconds(20));
        Assert.False(heat.IsOverheated);
    }

    [Fact]
    public void Between_shots_it_stays_hot()
    {
        BarrelHeat heat = new();
        heat.Rise(10);

        Assert.False(heat.Fall(TimeSpan.FromSeconds(3)));
        Assert.True(heat.Fall(TimeSpan.FromSeconds(6)));
        Assert.True(heat.Temperature < 10);
    }
}
