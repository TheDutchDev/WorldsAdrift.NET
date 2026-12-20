namespace WorldsAdrift.Domain.World.Creatures;

/// <summary>Creatures that fly together and defend each other.</summary>
public sealed class Herd(Species species, IslandEntity home)
{
    private readonly List<CreatureEntity> _members = [];

    public Species Species { get; } = species;

    /// <summary>The island around which they live.</summary>
    public IslandEntity Home { get; } = home;

    public IReadOnlyList<CreatureEntity> Members => _members;

    /// <summary>Where the leader goes. The others stay near it.</summary>
    public WorldPosition? Destination { get; set; }

    public bool IsLedBy(CreatureEntity creature) => _members.FirstOrDefault() == creature;

    public void Join(CreatureEntity creature) => _members.Add(creature);

    public void Lose(CreatureEntity creature) => _members.Remove(creature);
}
