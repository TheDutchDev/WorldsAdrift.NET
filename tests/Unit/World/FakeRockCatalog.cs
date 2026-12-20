using System.Numerics;
using WorldsAdrift.Domain.World.Resources;

namespace WorldsAdrift.Unit.World;

internal sealed class FakeRockCatalog : IRockCatalog
{
    public RockShape Get(string variant) =>
        new(variant, [.. Enumerable.Range(0, 8).Select(slot => new Hollow(new Vector3(slot, 0, 0), Quaternion.Identity))]);
}
