namespace WorldsAdrift.Domain.World;

/// <param name="Context">Selects a variant of the prefab. The client loads its own character with the context "Player".</param>
public sealed record Prefab(string Name, string Context = Prefab.DefaultContext)
{
    public const string DefaultContext = "Default";
}
