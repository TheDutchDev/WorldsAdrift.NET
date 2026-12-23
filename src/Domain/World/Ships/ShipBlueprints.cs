namespace WorldsAdrift.Domain.World.Ships;

/// <summary>The blueprints of one character. Each has its own name.</summary>
public sealed class ShipBlueprints(IEnumerable<ShipBlueprint>? blueprints = null)
{
    private readonly List<ShipBlueprint> _blueprints = [.. blueprints ?? []];

    public IReadOnlyList<ShipBlueprint> All => _blueprints;

    public ShipBlueprint? Find(string name) => _blueprints.Find(blueprint => blueprint.Name == name);

    /// <summary>Returns false when the name is taken.</summary>
    public bool Add(ShipBlueprint blueprint)
    {
        if (Find(blueprint.Name) is not null)
        {
            return false;
        }

        _blueprints.Add(blueprint);
        return true;
    }

    /// <summary>Returns false when there is no such blueprint, or when the new name is taken.</summary>
    public bool Rename(string name, string newName)
    {
        int index = _blueprints.FindIndex(blueprint => blueprint.Name == name);
        if (index < 0 || Find(newName) is not null)
        {
            return false;
        }

        _blueprints[index] = _blueprints[index] with { Name = newName };
        return true;
    }

    public bool Delete(string name) => _blueprints.RemoveAll(blueprint => blueprint.Name == name) > 0;
}
