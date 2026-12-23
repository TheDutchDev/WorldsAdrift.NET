using Bossa.Travellers.Inventory;
using Bossa.Travellers.Player;
using Improbable;

namespace WorldsAdrift.EndToEnd;

public sealed class InventoryTests : IAsyncLifetime
{
    private readonly RunningServer _server = new();
    private LobbyVisit _visit = null!;
    private WorldClient _client = null!;
    private EntityId _player;

    public async Task InitializeAsync()
    {
        _visit = await _server.VisitLobby("Ayla");
        Enter();
    }

    public Task DisposeAsync()
    {
        _client.Dispose();
        _server.Dispose();
        return Task.CompletedTask;
    }

    [Fact]
    public void A_new_player_wears_the_clothes_chosen_in_the_lobby()
    {
        ScalaSlottedInventoryItem shirt = Assert.Single(Items, item => item.slotType == "Body");
        Assert.Equal("torso_squireVariantA", shirt.itemTypeId);
        Assert.Equal("#FF0000", shirt.meta["PrimaryColor"]);
        Assert.Equal("legs_boots", Assert.Single(Items, item => item.slotType == "Feet").itemTypeId);
        Assert.DoesNotContain(Items, item => item.slotType == "Head");
    }

    [Fact]
    public void Items_can_be_moved_and_split()
    {
        ScalaSlottedInventoryItem iron = Find("iron");

        Ask(new InventoryModificationState.Update().AddMoveItem(new MoveItem(_player, iron.itemId, 2, 15, true, false)));
        Assert.Equal((2, 15, true), (Find("iron").xPosition, Find("iron").yPosition, Find("iron").rotated));

        Ask(new InventoryModificationState.Update().AddSplitItemStack(new SplitItemStack(_player, _player, iron.itemId, 5, 15, false, 100)));
        Assert.Equal([100, iron.amount - 100], Items.Where(item => item.itemTypeId == "iron").Select(item => item.amount).Order());
    }

    [Fact]
    public void A_refused_request_gets_the_unchanged_inventory_as_answer()
    {
        ScalaSlottedInventoryItem iron = Find("iron");

        Ask(new InventoryModificationState.Update().AddMoveItem(new MoveItem(_player, iron.itemId, 50, 50, false, false)));

        Assert.Equal((iron.xPosition, iron.yPosition), (Find("iron").xPosition, Find("iron").yPosition));
    }

    [Fact]
    public void Clothing_can_be_taken_off_and_put_on()
    {
        int shirt = Items.Single(item => item.slotType == "Body").itemId;

        Ask(new InventoryModificationState.Update().AddUnequipWearable(new UnequipWearable("Body", -1, false, shirt)));
        Assert.Equal("None", Items.Single(item => item.itemId == shirt).slotType);

        Ask(new InventoryModificationState.Update().AddEquipWearable(new EquipWearable(shirt, -1, false)));
        Assert.Equal("Body", Items.Single(item => item.itemId == shirt).slotType);
    }

    [Fact]
    public void The_inventory_is_kept_after_leaving()
    {
        int iron = Find("iron").itemId;
        Ask(new InventoryModificationState.Update().AddRemoveItem(new RemoveItem(_player, iron, false)));
        Assert.DoesNotContain(Items, item => item.itemId == iron);
        int[] before = [.. Items.Select(item => item.itemId)];
        _client.Dispose();

        Enter();

        Assert.Equal(before, Items.Select(item => item.itemId));
    }

    private IEnumerable<ScalaSlottedInventoryItem> Items =>
        ((InventoryState.Data)_client.WaitForComponent<InventoryState>(_player)).Value.inventoryList;

    private ScalaSlottedInventoryItem Find(string itemType) => Items.First(item => item.itemTypeId == itemType);

    private void Enter()
    {
        _client = _server.EnterWorld(_visit);
        _player = _client.WaitForEntity("Traveller");
        _client.WaitForAuthority<InventoryModificationState>(_player);
    }

    private void Ask(InventoryModificationState.Update request)
    {
        bool isAnswered = false;
        _client.OnUpdate<InventoryState>(_ => isAnswered = true);
        _client.Send(_player, request);
        _client.WaitUntil(() => isAnswered, "the answer to an inventory request");
    }
}
