using System.Numerics;
using WorldsAdrift.Domain.World.Weather;

namespace WorldsAdrift.Unit.World;

public sealed class BreezeTests
{
    private readonly Breeze _breeze = new();

    [Fact]
    public void It_starts_as_the_wind_that_clients_assume() =>
        Assert.True((_breeze.Wind - new Vector3(1, 0, -2)).Length() < 0.01f);

    [Fact]
    public void It_changes_slowly_and_never_becomes_a_storm()
    {
        Vector3 before = _breeze.Wind;
        for (int i = 0; i < 1000; i++)
        {
            _breeze.Advance(TimeSpan.FromSeconds(10));
            Assert.InRange((_breeze.Wind - before).Length(), 0, 0.2f);
            Assert.InRange(_breeze.Wind.Length(), 1, 3.5f);
            Assert.InRange(_breeze.Pressure, 0.1f, 0.9f);
            before = _breeze.Wind;
        }
    }
}
