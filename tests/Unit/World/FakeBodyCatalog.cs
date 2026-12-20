using WorldsAdrift.Domain.World.Physics;

namespace WorldsAdrift.Unit.World;

internal sealed class FakeBodyCatalog : IBodyCatalog
{
    public BodyModel Get(string name) => new(name, Mass: 1, Drag: 0, Friction: 0, Parts: []);
}
