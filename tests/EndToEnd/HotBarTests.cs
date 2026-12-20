using Bossa.Travellers.Interact;
using Bossa.Travellers.Inventory;
using Bossa.Travellers.Player;
using Improbable;

namespace WorldsAdrift.EndToEnd;

public sealed class HotBarTests : IAsyncLifetime
{
    private const int Slot = 5;
    private const string Torch = "Torch";

    private readonly RunningServer _server = new();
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
    public async Task Everyone_sees_the_selected_item_in_the_hand_until_another_slot_is_selected()
    {
        using WorldClient other = _server.EnterWorld(await _server.VisitLobby("Bram"));
        int torch = PutTorchOnHotBar();

        _client.Send(_player, new InteractAgentState.Update().SetSelectedHotbar(Slot).SetItemSlot(torch));

        foreach (WorldClient client in new[] { _client, other })
        {
            var held = (EquippableItemState.Data)client.WaitForComponent<EquippableItemState>(client.WaitForEntity(Torch));
            Assert.Equal((_player, Slot, torch), (held.Value.player, held.Value.slotId, held.Value.equipmentItemId));
        }

        _client.Send(_player, new InteractAgentState.Update().SetSelectedHotbar(0).SetItemSlot(-2));

        _client.WaitUntil(() => !_client.Prefabs.ContainsValue(Torch), "the torch to disappear");
        other.WaitUntil(() => !other.Prefabs.ContainsValue(Torch), "the torch to disappear for others");
    }

    [Fact]
    public void A_player_can_exit_after_a_countdown()
    {
        ServerLogoutState.Update? answer = null;
        _client.OnUpdate<ServerLogoutState>(update => answer = (ServerLogoutState.Update)update);

        _client.Send(_player, new LogoutState.Update().AddRequestLogout(new RequestLogout()));
        _client.WaitUntil(() => answer is not null, "the countdown");
        Assert.Equal(5000, Assert.Single(answer!.logoutResponse).playerLogoutMillis.Value);

        answer = null;
        _client.Send(_player, new LogoutState.Update().AddLogOutCleanly(new LogOutCleanly(true)));
        _client.WaitUntil(() => answer is not null, "the goodbye");
        Assert.True(Assert.Single(answer!.cleanLogoutAck).quit);
    }

    private int PutTorchOnHotBar()
    {
        int torch = Items().Single(item => item.itemTypeId == "torch").itemId;
        _client.Send(_player, new InventoryModificationState.Update().AddAssignToHotBar(new AssignToHotBar(torch, Slot, false)));
        _client.WaitUntil(() => Items().Single(item => item.itemId == torch).hotBarSlotNum == Slot, "the torch on the hot bar");
        return torch;
    }

    private IEnumerable<ScalaSlottedInventoryItem> Items() =>
        ((InventoryState.Data)_client.WaitForComponent<InventoryState>(_player)).Value.inventoryList;
}
