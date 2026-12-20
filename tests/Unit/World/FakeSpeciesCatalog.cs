using WorldsAdrift.Domain.World.Creatures;

namespace WorldsAdrift.Unit.World;

/// <summary>Without creatures, unless a test adds them before the world starts.</summary>
internal sealed class FakeSpeciesCatalog : ISpeciesCatalog
{
    public List<Species> Species { get; } = [];

    public IReadOnlyList<Species> All => Species;
}
