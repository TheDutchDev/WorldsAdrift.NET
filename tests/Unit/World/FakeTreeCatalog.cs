using WorldsAdrift.Domain.World.Resources;
using WorldsAdrift.Unit.Items;

namespace WorldsAdrift.Unit.World;

internal sealed class FakeTreeCatalog : ITreeCatalog
{
    public IReadOnlyCollection<TreeSpecies> All => [Get("palm")];

    public TreeSpecies Get(string id) =>
        new(id, TestItems.Oak.Id, Sections: 6, Trunk: 1, [new TreeBranch(0, [1, 2, 3, 4, 5])], Shapes: []);
}
