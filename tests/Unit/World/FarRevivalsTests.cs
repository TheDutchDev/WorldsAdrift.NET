using WorldsAdrift.Application.World.Surviving;
using WorldsAdrift.Domain.Characters;

namespace WorldsAdrift.Unit.World;

public sealed class FarRevivalsTests
{
    [Fact]
    public void Two_a_day_are_possible()
    {
        FakeClock clock = new();
        FarRevivals revivals = new(clock);
        CharacterUid ayla = CharacterUid.New();
        DateTimeOffset start = clock.GetUtcNow();

        Assert.True(revivals.TryUse(ayla));
        clock.Advance(TimeSpan.FromHours(1));
        Assert.True(revivals.TryUse(ayla));
        Assert.False(revivals.TryUse(ayla));
        Assert.Equal(start.AddDays(1), revivals.NextFor(ayla));
        Assert.Equal(2, revivals.LeftFor(CharacterUid.New()));

        clock.Advance(TimeSpan.FromHours(23));
        Assert.Equal(1, revivals.LeftFor(ayla));
        Assert.Null(revivals.NextFor(ayla));
    }
}
