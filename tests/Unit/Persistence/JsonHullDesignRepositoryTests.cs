using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.Ships;
using WorldsAdrift.Persistence;
using WorldsAdrift.Persistence.Catalogue;

namespace WorldsAdrift.Unit.Persistence;

public sealed class JsonHullDesignRepositoryTests : IDisposable
{
    private readonly string _file = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.json");

    [Fact]
    public void Designs_survive_a_restart_until_the_character_is_deleted()
    {
        CharacterUid character = CharacterUid.New();
        HullDesigns designs = new(new HullCatalog().StandardDesigns);
        designs.Rename(0, "Ark");

        new JsonHullDesignRepository(_file).Save(character, designs);
        JsonHullDesignRepository repository = new(_file);

        HullDesigns loaded = repository.Find(character)!;
        Assert.Equal(designs.Slots.Select(design => (design.Id, design.Name)), loaded.Slots.Select(design => (design.Id, design.Name)));
        Assert.Equal(designs.Slots[1].Hull.Data, loaded.Slots[1].Hull.Data);

        repository.Delete(character);
        Assert.Null(new JsonHullDesignRepository(_file).Find(character));
    }

    public void Dispose() => File.Delete(_file);
}
