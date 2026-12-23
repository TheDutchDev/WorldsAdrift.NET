using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Inventories;
using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Lore;
using WorldsAdrift.Unit.Items;

namespace WorldsAdrift.Unit.World;

public sealed class LoreTests
{
    private const int KnowledgeOfPiece = 125;

    private static readonly ClientId Client = new(7);
    private static readonly Character Ayla = new(CharacterUid.New(), "Ayla");
    private static readonly LoreId First = new("Diary", 1);
    private static readonly LoreId Second = new("Diary", 2);

    private readonly WorldFixture _world = new(new WorldOptions());
    private readonly PlayerEntity _player;

    public LoreTests()
    {
        _world.Inventories.Saved[Ayla.Uid] = [];
        _world.Enter(Client, Ayla);
        _player = _world.SessionOf(Client).Player;
    }

    [Fact]
    public void A_collected_piece_moves_to_the_log_book_and_teaches_something()
    {
        Collect(First);

        Assert.True(_player.Inventory.IsEmpty);
        Assert.Equal([First], _player.Knowledge.Lore);
        Assert.Equal((KnowledgeOfPiece, KnowledgeOfPiece), (_player.Knowledge.Points, _player.Knowledge.LifetimePoints));
        Assert.Equal([First], _world.Knowledge.Find(Ayla.Uid)!.Lore);
        Assert.Equal("Day one.", Assert.Single(_world.LoreProtocol.Told).Text);
    }

    [Fact]
    public void A_piece_that_is_known_already_is_kept_to_give_away()
    {
        Collect(First);
        Collect(First);

        Assert.Equal(First, Assert.Single(_player.Inventory.Items).Stack.Lore);
        Assert.Equal(KnowledgeOfPiece, _player.Knowledge.Points);
    }

    [Fact]
    public void A_client_can_only_read_what_the_player_collected()
    {
        Collect(Second);
        _world.LoreProtocol.Questions = [First, Second];

        _world.Update(Client, _player.Id, PlayerComponents.LoreRequest);

        Assert.Equal(Second, Assert.Single(_world.LoreProtocol.Told).Id);
    }

    [Theory]
    [InlineData(1, 75)]
    [InlineData(3, 125)]
    [InlineData(7, 250)]
    [InlineData(12, 500)]
    public void Longer_writings_teach_more(int pieces, int knowledge) =>
        Assert.Equal(knowledge, new LorePiece(First, pieces, string.Empty).Knowledge);

    private void Collect(LoreId piece)
    {
        _player.Inventory.Add(new ItemStack(TestItems.Lore) { Lore = piece });
        _world.InventoryProtocol.Scrapped = new ItemReference(_player.Id, _player.Inventory.Items.Single().Id);
        _world.Update(Client, _player.Id, PlayerComponents.InventoryRequest);
    }
}
