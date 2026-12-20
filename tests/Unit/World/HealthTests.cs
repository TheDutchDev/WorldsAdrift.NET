using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Unit.World;

public sealed class HealthTests
{
    private readonly Health _health = new();

    [Fact]
    public void Wounds_heal_after_a_rest()
    {
        _health.Harm(50);
        Assert.Equal(150, _health.Points);

        _health.Recover(TimeSpan.FromSeconds(10));
        Assert.Equal(150, _health.Points);

        _health.Recover(TimeSpan.FromSeconds(5));
        Assert.Equal(160, _health.Points);

        _health.Recover(TimeSpan.FromSeconds(60));
        Assert.Equal(Health.Full, _health.Points);
    }

    [Fact]
    public void The_dead_do_not_heal_and_cannot_die_again()
    {
        _health.Harm(500);
        _health.Harm(10);
        _health.Recover(TimeSpan.FromMinutes(5));

        Assert.False(_health.IsAlive);
        Assert.Equal(0, _health.Points);
        Assert.Equal(1, _health.Deaths);
    }

    [Fact]
    public void Nobody_is_hurt_by_less_than_nothing()
    {
        _health.Harm(50);

        _health.Harm(-20);

        Assert.Equal(150, _health.Points);
    }
}
