using WorldsAdrift.Domain.World.Ships;

namespace WorldsAdrift.Unit.World;

public sealed class ShipEffectTests
{
    private static readonly DateTimeOffset Now = DateTimeOffset.UnixEpoch;

    [Fact]
    public void The_next_one_has_to_wait()
    {
        ShipEffect effect = new(duration: TimeSpan.FromSeconds(20), pause: TimeSpan.FromSeconds(60));

        Assert.True(effect.Begin(Now));
        Assert.True(effect.IsActive);
        effect.End();

        Assert.False(effect.IsActive);
        Assert.False(effect.Begin(Now + TimeSpan.FromSeconds(79)));
        Assert.True(effect.Begin(Now + TimeSpan.FromSeconds(80)));
    }
}
