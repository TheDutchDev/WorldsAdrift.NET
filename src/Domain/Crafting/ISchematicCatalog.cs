namespace WorldsAdrift.Domain.Crafting;

public interface ISchematicCatalog
{
    IReadOnlyCollection<Schematic> Schematics { get; }

    Schematic? Find(string id);
}
