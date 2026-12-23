using WorldsAdrift.Domain.World.Placed;

namespace WorldsAdrift.Unit.World;

public sealed class ClaimTests
{
    private static readonly DateTimeOffset Built = new(2019, 7, 1, 12, 0, 0, TimeSpan.Zero);

    [Theory]
    [InlineData(29, Vulnerability.HyperVulnerable)]
    [InlineData(31, Vulnerability.Invulnerable)]
    [InlineData((24 * 60) + 29, Vulnerability.Invulnerable)]
    [InlineData((24 * 60) + 31, Vulnerability.Vulnerable)]
    public void A_new_tower_is_weak_for_half_an_hour_and_safe_for_a_day(int minutes, Vulnerability expected) =>
        Assert.Equal(expected, NewClaim().VulnerabilityAt(Built.AddMinutes(minutes)));

    [Theory]
    [InlineData(22, Vulnerability.Invulnerable)]
    [InlineData(23, Vulnerability.Vulnerable)]
    [InlineData(25, Vulnerability.Vulnerable)]
    [InlineData(26, Vulnerability.Invulnerable)]
    public void After_that_it_can_be_attacked_three_hours_a_day(int hour, Vulnerability expected)
    {
        DateTimeOffset laterDay = new(2019, 7, 10, 0, 0, 0, TimeSpan.Zero);

        Assert.Equal(expected, (NewClaim() with { VulnerableFrom = 23 }).VulnerabilityAt(laterDay.AddHours(hour)));
    }

    private static Claim NewClaim() => new("alliance", "The Cardinals", Built);
}
