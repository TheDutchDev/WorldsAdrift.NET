using WorldsAdrift.Domain.World.Lore;
using WorldsAdrift.Persistence;

namespace WorldsAdrift.Unit.Persistence;

public sealed class JsonLoreLibraryTests : IDisposable
{
    private readonly string _file = Path.GetTempFileName();

    public void Dispose() => File.Delete(_file);

    [Fact]
    public void Writings_are_read_from_a_file()
    {
        File.WriteAllText(_file, """[{"title": "Diary", "number": 2, "piecesInSet": 3, "text": "Day two."}]""");

        JsonLoreLibrary library = new(_file);

        Assert.Equal(new LorePiece(new LoreId("Diary", 2), PiecesInSet: 3, "Day two."), library.Find(new LoreId("Diary", 2)));
        Assert.Null(library.Find(new LoreId("Diary", 1)));
    }

    [Fact]
    public void Without_a_file_there_are_no_writings() => Assert.Empty(new JsonLoreLibrary(_file + ".missing").Pieces);
}
