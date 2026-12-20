using WorldsAdrift.Domain.World.Resources;
using WorldsAdrift.Unit.Items;

namespace WorldsAdrift.Unit.World;

internal sealed class FakeTreeCatalog : ITreeCatalog
{
    public TreeSpecies Get(string id) => new(id, TestItems.Oak.Id, Sections: 4);
}
