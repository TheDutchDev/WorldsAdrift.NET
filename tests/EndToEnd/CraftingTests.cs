using Bossa.Travellers.Craftingstation;
using Bossa.Travellers.Inventory;
using Bossa.Travellers.Player;
using Improbable;

namespace WorldsAdrift.EndToEnd;

public sealed class CraftingTests : IAsyncLifetime
{
    /// <summary>Takes three seconds and 10 metal.</summary>
    private const string Bullets = "pistolBullets";

    private readonly RunningServer _server = new();
    private WorldClient _client = null!;
    private EntityId _player;

    public async Task InitializeAsync()
    {
        _client = _server.EnterWorld(await _server.VisitLobby("Ayla"));
        _player = _client.WaitForEntity("Traveller");
        _client.WaitForAuthority<PlayerCraftingInteractionState>(_player);
    }

    public Task DisposeAsync()
    {
        _client.Dispose();
        _server.Dispose();
        return Task.CompletedTask;
    }

    [Fact]
    public void The_player_knows_schematics() => Assert.Contains(
        Bullets, ((SchematicsLearnerClientState.Data)_client.WaitForComponent<SchematicsLearnerClientState>(_player)).Value.defaultSchematics);

    /// <summary>The client already shows the new schematic while the server still answers about the old one.</summary>
    [Fact]
    public void The_workbench_always_has_enough_slots_for_the_client()
    {
        Assert.Equal(4, Workbench.slottedMaterials.Count);

        Choose(Bullets);

        Assert.Equal(4, Workbench.slottedMaterials.Count);
    }

    [Fact]
    public void Materials_go_to_the_workbench_and_back()
    {
        int iron = AmountOf("iron");
        Choose(Bullets);

        AddIron();
        Assert.Equal(("iron", 10), (Workbench.slottedMaterials[0].rawMaterial.materialTypeId, Workbench.slottedMaterials[0].amount));
        Assert.Equal(iron - 10, AmountOf("iron"));

        Ask(new PlayerCraftingInteractionState.Update().AddReturnItemToInventory(
            new ReturnItemToInventory(_player, -1, CraftingSlotType.Main)));
        Assert.Equal(0, Workbench.slottedMaterials[0].amount);
        Assert.Equal(iron, AmountOf("iron"));
    }

    [Fact]
    public void Crafting_produces_the_item_after_its_time()
    {
        List<string> events = [];
        _client.OnUpdate<CraftingStationClientState>(received =>
        {
            var update = (CraftingStationClientState.Update)received;
            events.AddRange(update.craftingStarted.Select(started => $"started {started.schematicId} {started.readyInSeconds}"));
            events.AddRange(update.craftingCompleted.Select(completed => $"completed {completed.schematicId}"));
        });
        int before = AmountOf(Bullets);
        Choose(Bullets);
        AddIron();

        Ask(new PlayerCraftingInteractionState.Update().AddStartPlayerCrafting(new StartPlayerCrafting()));
        Assert.Equal([$"started {Bullets} 3"], events);
        Assert.Equal(before, AmountOf(Bullets));

        _client.WaitUntil(() => AmountOf(Bullets) > before, "the crafted bullets");
        Assert.Equal([$"started {Bullets} 3", $"completed {Bullets}"], events);
        Assert.Equal(0, Workbench.slottedMaterials[0].amount);
    }

    private CraftingStationClientStateData Workbench =>
        ((CraftingStationClientState.Data)_client.WaitForComponent<CraftingStationClientState>(_player)).Value;

    private IEnumerable<ScalaSlottedInventoryItem> Items =>
        ((InventoryState.Data)_client.WaitForComponent<InventoryState>(_player)).Value.inventoryList;

    private int AmountOf(string itemType) => Items.Where(item => item.itemTypeId == itemType).Sum(item => item.amount);

    private void Choose(string schematic) => Ask(new PlayerCraftingInteractionState.Update().AddSetSchematic(new SetSchematic(schematic)));

    private void AddIron() => Ask(new PlayerCraftingInteractionState.Update().AddAddItemFromInventory(
        new AddItemFromInventory(_player, Items.First(item => item.itemTypeId == "iron").itemId, 0, CraftingSlotType.Main)));

    private void Ask(PlayerCraftingInteractionState.Update request)
    {
        bool isAnswered = false;
        _client.OnUpdate<InventoryState>(_ => isAnswered = true);
        _client.Send(_player, request);
        _client.WaitUntil(() => isAnswered, "the answer to a crafting request");
    }
}
