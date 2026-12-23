using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Unit.World;

public sealed class ConditionTests
{
    [Fact]
    public void Something_stops_working_before_it_is_destroyed()
    {
        Condition condition = new(100);

        condition.Worsen(80);
        Assert.True(condition.IsWorking);

        condition.Worsen(1);
        Assert.False(condition.IsWorking);
        Assert.False(condition.IsDestroyed);

        condition.Worsen(500);
        Assert.True(condition.IsDestroyed);
    }

    [Fact]
    public void It_never_becomes_better_than_new()
    {
        Condition condition = new(100, damage: 30);

        condition.Mend(20);
        Assert.Equal(10, condition.Damage);

        condition.Mend(20);
        Assert.Equal(100, condition.Left);
    }
}
