using WorldsAdrift.Domain.World.Ships;

namespace WorldsAdrift.Unit.Ships;

/// <summary>The expected times come from the calculator that players of the original game made.</summary>
public sealed class EngineHeatTests
{
    private static readonly TimeSpan Second = TimeSpan.FromSeconds(1);

    [Theory]
    [InlineData(50, 35, 25, 196)]
    [InlineData(80, 35, 25, 73)]
    public void A_strong_engine_overheats_after_a_while(float power, float limit, float cooling, int seconds) =>
        Assert.InRange(SecondsToOverheat(new EngineHeat(power, limit, cooling)), seconds - 4, seconds + 4);

    [Fact]
    public void A_weak_engine_never_overheats() => Assert.Equal(3600, SecondsToOverheat(new EngineHeat(power: 30, limit: 40, cooling: 45)));

    [Fact]
    public void A_hot_engine_works_again_when_it_is_cool_enough()
    {
        EngineHeat heat = new(power: 80, limit: 35, cooling: 25);
        SecondsToOverheat(heat);

        heat.Advance(effort: 0, TimeSpan.FromSeconds(30));
        Assert.True(heat.IsOverheated);

        heat.Advance(effort: 0, TimeSpan.FromSeconds(200));
        Assert.False(heat.IsOverheated);
    }

    private static int SecondsToOverheat(EngineHeat heat)
    {
        int seconds = 0;
        while (!heat.IsOverheated && seconds < 3600)
        {
            heat.Advance(effort: 1, Second);
            seconds++;
        }

        return seconds;
    }
}
