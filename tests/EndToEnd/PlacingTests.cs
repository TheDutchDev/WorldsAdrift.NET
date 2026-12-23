using Bossa.Travellers.Craftingstation;
using Bossa.Travellers.Interact;
using Bossa.Travellers.Inventory;
using Bossa.Travellers.Items;
using Bossa.Travellers.Player;
using Bossa.Travellers.Salvaging;
using Improbable;

namespace WorldsAdrift.EndToEnd;

public sealed class PlacingTests : IAsyncLifetime
{
    private readonly RunningServer _server = new();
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
    public void A_box_can_be_placed_opened_and_filled()
    {
        EntityId box = _islander.Place("makeshiftStorage", "MakeshiftStorage");

        _islander.Open(box);

        ScalaSlottedInventoryItem iron = _islander.ItemsIn(_islander.Entity).First(item => item.itemTypeId == "iron");
        _client.Send(_islander.Entity, new InventoryModificationState.Update().AddCrossInventoryMoveItem(
            new CrossInventoryMoveItem(_islander.Entity, box, iron.itemId, 2, 1, false, false)));
        _client.WaitUntil(() => _islander.ItemsIn(box).Any(), "the iron in the box");

        ScalaSlottedInventoryItem moved = Assert.Single(_islander.ItemsIn(box));
        Assert.Equal((iron.amount, 2, 1), (moved.amount, moved.xPosition, moved.yPosition));

        _client.Send(_islander.Entity, new InteractAgentState.Update().AddReleaseInteraction(new ReleaseInteraction(box)));
        _client.WaitUntil(() => !_islander.UseOf(box).inUseBy.IsValid(), "the box to be closed");
    }

    /// <summary>The client fails at salvaging something that is made of nothing.</summary>
    [Fact]
    public void A_placed_item_is_made_of_itself()
    {
        EntityId box = _islander.Place("makeshiftStorage", "MakeshiftStorage");

        SalvageAndRepairStateData condition = ((SalvageAndRepairState.Data)_client.WaitForComponent<SalvageAndRepairState>(box)).Value;

        Assert.Equal("makeshiftStorage", Assert.Single(condition.originalMaterials).rawMaterial.materialTypeId);
    }

    [Theory]
    [InlineData("campfire", "Campfire", 5)]
    [InlineData("craftingStation", "CraftingStation", 30)]
    public void A_station_can_be_placed_and_opened(string item, string prefab, float reach)
    {
        EntityId station = _islander.Place(item, prefab);
        Assert.Equal(reach, Assert.Single(_islander.UseOf(station).interactions).radius);
        EntityId? openedBy = null;
        _client.OnUpdate<CraftingStationClientState>(update =>
            openedBy ??= ((CraftingStationClientState.Update)update).playerStartCrafting.Select(opened => (EntityId?)opened.playerId).FirstOrDefault());

        _islander.Open(station);

        _client.WaitUntil(() => openedBy == _islander.Entity, "the station to open");
    }

    [Fact]
    public void Chests_have_loot()
    {
        EntityId chest = _client.WaitForEntity("LootChest_001");

        Assert.NotEmpty(_islander.ItemsIn(chest));
        Assert.Equal(InteractVerb.Inventory, Assert.Single(_islander.UseOf(chest).interactions).verb);
    }
}
