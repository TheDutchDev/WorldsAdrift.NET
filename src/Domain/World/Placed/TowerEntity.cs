using WorldsAdrift.Domain.Items;

namespace WorldsAdrift.Domain.World.Placed;

/// <summary>With this an alliance claims an island. It has a radar, and can speak to everyone around.</summary>
public sealed class TowerEntity : PlacedEntity
{
    /// <summary>How far its radar and its voice reach, in metres.</summary>
    public const float Range = 2_000;

    /// <summary>A guess.</summary>
    private const int Toughness = 2_000;

    /// <summary>What one hit with the salvage tool does. A guess.</summary>
    private const int SalvageHarm = 10;

    private const int LongestName = 32;
    private const int HoursPerDay = 24;

    /// <summary>With less than this it falls over.</summary>
    private const float LeastToStand = 0.1f;

    private const int WeaknessWhileBuilding = 5;
    private const int RecoveryWhileInvulnerable = 50;

    public TowerEntity(EntityId id, PlacedItem origin) : base(id, origin)
    {
        Claim = origin.Claim ?? throw new ArgumentException("A tower always belongs to an alliance.", nameof(origin));
        Condition = new Condition(Toughness, Claim.Damage) { LeastToWork = LeastToStand };
        Become(Vulnerability.HyperVulnerable);
    }

    public Claim Claim { get; private set; }

    public string Name => Claim.Name ?? "Unnamed";

    public Vulnerability Vulnerability { get; private set; }

    public override Condition Condition { get; }

    public override float ViewDistance => Range;

    /// <summary>Only what is left of it can be taken away.</summary>
    public override ItemStack? Yield => Condition.IsWorking ? null : base.Yield;

    /// <summary>Unlike everything else, the salvage tool does not do more to a tower that is being built.</summary>
    public int HarmBySalvaging => Vulnerability == Vulnerability.HyperVulnerable ? SalvageHarm / WeaknessWhileBuilding : SalvageHarm;

    public override PlacedItem ToPlacedItem() => base.ToPlacedItem() with { Claim = Claim with { Damage = Condition.Damage } };

    /// <summary>Whether the player can do more than look at it.</summary>
    public bool Obeys(PlayerEntity player) => Condition.IsWorking && Belongs(player);

    public bool Belongs(PlayerEntity player) => player.Affiliation.Alliance == Claim.Alliance;

    public bool Rename(string name)
    {
        if (Claim.Name is not null || string.IsNullOrWhiteSpace(name) || name.Length > LongestName || !name.All(IsFitForName))
        {
            return false;
        }

        Claim = Claim with { Name = name.Trim() };
        return true;
    }

    public bool Schedule(int hour)
    {
        if (Claim.VulnerableFrom is not null || hour is < 0 or >= HoursPerDay)
        {
            return false;
        }

        Claim = Claim with { VulnerableFrom = hour };
        return true;
    }

    /// <summary>Returns whether its vulnerability changed.</summary>
    public bool Follow(DateTimeOffset time)
    {
        Vulnerability current = Claim.VulnerabilityAt(time);
        bool isChange = current != Vulnerability;
        Become(current);
        return isChange;
    }

    private static bool IsFitForName(char character) => char.IsLetter(character) || character == ' ';

    private void Become(Vulnerability vulnerability)
    {
        Vulnerability = vulnerability;
        Condition.Weakness = vulnerability switch
        {
            Vulnerability.HyperVulnerable => WeaknessWhileBuilding,
            Vulnerability.Invulnerable => 0,
            _ => 1,
        };
        Condition.Recovery = vulnerability == Vulnerability.Invulnerable ? RecoveryWhileInvulnerable : 1;
    }
}
