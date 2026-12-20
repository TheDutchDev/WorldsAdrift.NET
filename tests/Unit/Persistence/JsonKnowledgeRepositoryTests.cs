using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.Crafting;
using WorldsAdrift.Persistence;
using WorldsAdrift.Persistence.Catalogue;

namespace WorldsAdrift.Unit.Persistence;

public sealed class JsonKnowledgeRepositoryTests : IDisposable
{
    private static readonly CharacterUid Character = CharacterUid.New();
    private static readonly ShipPartCatalog Parts = new();
    private static readonly SchematicCatalog Schematics = new(new ItemCatalog(), Parts);
    private static readonly DatabankId Databank = new("island/0");

    private readonly string _file = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.json");

    [Fact]
    public void Knowledge_survives_a_restart()
    {
        Knowledge knowledge = new();
        knowledge.Learn(Databank, 25);
        Open().Save(Character, knowledge);

        Knowledge? restored = Open().Find(Character);

        Assert.NotNull(restored);
        Assert.Equal((25, 25), (restored.Points, restored.LifetimePoints));
        Assert.True(restored.Knows(Databank));
    }

    [Fact]
    public void Learned_schematics_survive_a_restart()
    {
        Schematic design = new Designer(new DesignCatalog(), Parts, new Random(1)).Create(new DesignBrief("modularEngine", Rarity.Rare));
        SchematicMemory memory = new(extraSlots: 3, [Schematics.Find("glider")!, design]);
        Open().Save(Character, new Knowledge(nodeUses: new Dictionary<string, int> { ["Glider"] = 1 }, memory: memory));

        Knowledge restored = Open().Find(Character)!;

        Assert.Equal(1, restored.NodeUses["Glider"]);
        Assert.Equal(3, restored.Memory.ExtraSlots);
        Assert.Equal(["glider", design.Id], restored.Memory.Schematics.Select(schematic => schematic.Id));
        Assert.Equal(design.Design!.Stats, restored.Memory.Find(design.Id)!.Design!.Stats);
    }

    [Fact]
    public void A_file_without_schematics_can_still_be_read()
    {
        File.WriteAllText(_file, $$"""{ "{{Character.Value}}": { "Points": 50, "LifetimePoints": 75, "Databanks": ["island/0"] } }""");

        Assert.Equal((50, 75, 0), (Open().Find(Character)!.Points, Open().Find(Character)!.LifetimePoints, Open().Find(Character)!.NodeUses.Count));
    }

    [Fact]
    public void A_deleted_character_knows_nothing()
    {
        Open().Save(Character, new Knowledge());
        Open().Delete(Character);

        Assert.Null(Open().Find(Character));
    }

    public void Dispose() => File.Delete(_file);

    private JsonKnowledgeRepository Open() => new(_file, Schematics, Parts);
}
