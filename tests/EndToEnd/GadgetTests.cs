using Bossa.Travellers.Inventory;
using Bossa.Travellers.Utilityslot;
using Improbable;

namespace WorldsAdrift.EndToEnd;

public sealed class GadgetTests : IAsyncLifetime
{
    private readonly RunningServer _server = new(items: ["bomb", "glider"]);
    private WorldClient _client = null!;
    private Islander _islander = null!;

    public async Task InitializeAsync()
    {
        _client = _server.EnterWorld(await _server.VisitLobby("Ayla"));
        _islander = new Islander(_client);
    }

    public Task DisposeAsync()
    {
        _client.Dispose();
        _server.Dispose();
        return Task.CompletedTask;
    }

    [Fact]
    public void A_bomb_explodes_after_a_while()
    {
        EntityId bomb = _islander.Place("bomb", "Bomb", _client.WaitForEntity("949069116@Island"));

        _client.WaitUntil(() => !_client.Prefabs.ContainsKey(bomb), "the bomb to explode");
    }

    [Fact]
    public void Gear_that_is_turned_on_is_shown_as_such()
    {
        _client.WaitForAuthority<UtilitySlotActivatedState>(_islander.Entity);
        int glider = _islander.ItemsIn(_islander.Entity).Single(item => item.itemTypeId == "glider").itemId;
        _client.Send(_islander.Entity, new InventoryModificationState.Update().AddEquipWearable(new EquipWearable(glider, 0, false)));
        _client.WaitUntil(() => Gear.itemIds.Contains(glider), "the glider to be worn");
        Assert.False(Gear.active[Gear.itemIds.IndexOf(glider)]);

        _client.Send(_islander.Entity, new UtilitySlotActivatedState.Update().SetBody(true));

        _client.WaitUntil(() => Gear.active[Gear.itemIds.IndexOf(glider)], "the glider to be in use");
    }

    private WearableUtilsStateData Gear =>
        ((WearableUtilsState.Data)_client.WaitForComponent<WearableUtilsState>(_islander.Entity)).Value;
}
