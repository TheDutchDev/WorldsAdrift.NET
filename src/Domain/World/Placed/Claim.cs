namespace WorldsAdrift.Domain.World.Placed;

/// <summary>The claim of an alliance to an island.</summary>
/// <param name="Alliance">Identifies the alliance.</param>
/// <param name="AllianceName">What others see.</param>
/// <param name="Since">When the tower was built.</param>
public sealed record Claim(string Alliance, string AllianceName, DateTimeOffset Since)
{
    /// <summary>How many hours a day the tower can be attacked.</summary>
    private const int VulnerableHours = 3;

    private const int HoursPerDay = 24;

    private static readonly TimeSpan TimeToBuild = TimeSpan.FromMinutes(30);
    private static readonly TimeSpan Respite = TimeSpan.FromHours(24);

    /// <summary>What the alliance called the tower. It can choose only once.</summary>
    public string? Name { get; init; }

    /// <summary>The hour (GMT) from which the tower can be attacked. The alliance can choose only once. Until then, it always can.</summary>
    public int? VulnerableFrom { get; init; }

    /// <summary>What the tower has suffered.</summary>
    public int Damage { get; init; }

    public Vulnerability VulnerabilityAt(DateTimeOffset time)
    {
        TimeSpan age = time - Since;
        return age < TimeToBuild ? Vulnerability.HyperVulnerable
            : age < TimeToBuild + Respite || !IsHourOfAttack(time.UtcDateTime.Hour) ? Vulnerability.Invulnerable
            : Vulnerability.Vulnerable;
    }

    private bool IsHourOfAttack(int hour) =>
        VulnerableFrom is not { } first || (hour - first + HoursPerDay) % HoursPerDay < VulnerableHours;
}
