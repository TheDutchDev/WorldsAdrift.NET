using WorldsAdrift.Domain.World.Physics;

namespace WorldsAdrift.Persistence.Catalogue;

public sealed class BodyCatalog : IBodyCatalog
{
    private readonly Dictionary<string, BodyModel> _bodies =
        CatalogueFile.Read<BodyModel>("bodies.json").ToDictionary(body => body.Name);

    public BodyModel Get(string name) => _bodies[name];
}
