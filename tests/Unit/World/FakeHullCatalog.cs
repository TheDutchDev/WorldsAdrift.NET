using WorldsAdrift.Domain.Ships;
using WorldsAdrift.Unit.Ships;

namespace WorldsAdrift.Unit.World;

internal sealed class FakeHullCatalog : IHullCatalog
{
    public IReadOnlyList<HullDesign> StandardDesigns { get; } =
    [
        new HullDesign("raft", "Raft", new HullDrawing().Add(0, 0, 1).ToHull()),
        new HullDesign("boat", "Boat", new HullDrawing().Add(0, 0, 2).Add(1, 0, 2).ToHull()),
    ];
}
