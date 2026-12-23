using Bossa.Travellers.Inventory;
using Bossa.Travellers.Player;
using Improbable;
using Improbable.Collections;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Lore;
using WorldsAdrift.Domain.World.Placed;
using WorldsAdrift.Persistence;
using WorldsAdrift.Persistence.Catalogue;
using EntityId = Improbable.EntityId;
using LorePiece = Bossa.Travellers.Player.LorePiece;
using Quaternion = System.Numerics.Quaternion;

namespace WorldsAdrift.EndToEnd;

public sealed class LoreTests : IAsyncLifetime
{
    private const string Saved = """[{"title": "Diary", "number": 1, "piecesInSet": 1, "text": "Day one."}]""";

    private readonly RunningServer _server = new(
        directory =>
        {
            Directory.CreateDirectory(directory);
            File.WriteAllText(Path.Combine(directory, RunningServer.LoreFile), Saved);
            StoreBox(directory);
        });

    private WorldClient _client = null!;
    private EntityId _player;

    public async Task InitializeAsync()
    {
        _client = _server.EnterWorld(await _server.VisitLobby("Ayla"));
        _player = _client.WaitForEntity("Traveller");
    }

    public Task DisposeAsync()
    {
        _client.Dispose();
        _server.Dispose();
        return Task.CompletedTask;
    }

    [Fact]
    public void A_piece_can_be_collected_and_read()
    {
        Islander islander = new(_client);
        EntityId box = _client.WaitForEntity("MakeshiftStorage");
        islander.Open(box);
        ScalaSlottedInventoryItem piece = Assert.Single(islander.ItemsIn(box));
        Assert.Equal(("Diary", "1"), (piece.meta["title"], piece.meta["pieceNumber"]));

        Map<string, LorePiece>? texts = null;
        _client.OnUpdate<LorePiecesCollectorGsimState>(update =>
            texts = ((LorePiecesCollectorGsimState.Update)update).requestLorePiecesDataResponse.Select(response => response.pieces).FirstOrDefault() ?? texts);
        _client.WaitForAuthority<InventoryModificationState>(_player);
        _client.Send(_player, new InventoryModificationState.Update().AddTryToConsume(new TryToConsume(box, piece.itemId)));
        _client.WaitUntil(() => texts is not null, "the text of the new piece");

        string id = Assert.Single(Collected);
        Assert.Equal(new LorePiece("Diary", 1, 1, "Day one."), texts![id]);
        _client.WaitUntil(() => !islander.ItemsIn(box).Any(), "the piece to leave the box");
        Assert.Equal(75, new Scholar(_client).Knowledge.knowledge);

        texts = null;
        _client.Send(_player, new LorePiecesCollectorClientState.Update().AddRequestLorePieces(new RequestLorePiecesData([id])));
        _client.WaitUntil(() => texts is not null, "the answer about the piece");
        Assert.Equal("Day one.", texts![id].text);
    }

    /// <summary>A box that somebody left behind, with a piece of writing in it.</summary>
    private static void StoreBox(string directory)
    {
        ItemCatalog items = new();
        ShipPartCatalog parts = new();
        Item piece = new(1, new ItemStack(items.Find(ItemType.Lore)!) { Lore = new LoreId("Diary", 1) }, new GridPosition(0, 0));
        PlacedItem box = new(new ItemStack(items.Find("makeshiftStorage")!), new WorldPosition(3, 10, 3), Quaternion.Identity, Contents: [piece]);
        new JsonPlacedItemRepository(
            Path.Combine(directory, RunningServer.PlacedItemFile), new ItemReader(items, new SchematicCatalog(items, parts), parts)).Save([box]);
    }

    private IList<string> Collected =>
        ((LorePiecesCollectorGsimState.Data)_client.WaitForComponent<LorePiecesCollectorGsimState>(_player)).Value.knownLore;
}
