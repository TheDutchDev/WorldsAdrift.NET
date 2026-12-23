using Bossa.Travellers.Controls;
using Bossa.Travellers.Craftingstation;
using Bossa.Travellers.Interact;
using Bossa.Travellers.Inventory;
using Bossa.Travellers.Player;
using Bossa.Travellers.Scanning;
using Bossa.Travellers.Ship;
using Improbable;
using WorldsAdrift.Domain.Ships;

namespace WorldsAdrift.EndToEnd;

public sealed class ShipDeviceTests : IAsyncLifetime
{
    private const string Pigment = "navyPigment";

    private readonly RunningServer _server = new(
        directory => StoredDinghy.Write(directory, attached: [ShipPartKind.Loom, ShipPartKind.Generator, ShipPartKind.Core, ShipPartKind.Seat, ShipPartKind.Instrument]),
        items: ["clothMakeshift", Pigment, "moonshine", "atlasShard"],
        amount: 20);

    private WorldClient _client = null!;
    private Islander _islander = null!;

    public async Task InitializeAsync()
    {
        _client = _server.EnterWorld(await _server.VisitLobby("Ayla"));
        _islander = new Islander(_client);
        _client.WaitForAuthority<PlayerCraftingInteractionState>(_islander.Entity);
    }

    public Task DisposeAsync()
    {
        _client.Dispose();
        _server.Dispose();
        return Task.CompletedTask;
    }

    [Fact]
    public void Clothes_can_be_coloured_at_a_loom()
    {
        Scholar scholar = new(_client);
        scholar.ScanDatabanks(2);
        Assert.All(
            ["RevivalChamberInterface", "Shipbuilding", "Trunk", "Mounted Box", "Storage Container", "Loom", "Penitent's Hood"],
            node => Assert.Equal(KnowledgeUseResponseType.Success, scholar.Buy(node)));
        EntityId loom = _client.WaitForEntity("Loom01");
        _islander.Open(loom);
        _client.Send(_islander.Entity, new PlayerCraftingInteractionState.Update().SetCraftingStationEntityId(loom).AddSetSchematic(new SetSchematic("head_scarfhood")));
        _client.WaitUntil(() => StationOf(loom).clientSchematicId.Length > 0, "the schematic on the loom");

        Add(loom, "clothMakeshift", CraftingSlotType.Main);
        Add(loom, Pigment, CraftingSlotType.Customization);

        _client.WaitUntil(
            () => StationOf(loom).slottedMaterials[0] is { amount: 10, customizationMaterial.HasValue: true }, "the materials on the loom");
        Assert.Equal(Pigment, StationOf(loom).slottedMaterials[0].customizationMaterial.Value.materialTypeId);
    }

    [Fact]
    public void Moonshine_boosts_the_engines()
    {
        EntityId tank = _client.WaitForEntity("PowerGenerator01");
        EntityId ship = _client.WaitForEntity("ShipFrame");

        _client.Send(_islander.Entity, new InteractAgentState.Update().AddInteractWithObject(new InteractWithObject(tank, InteractVerb.ShipBoost)));

        _client.WaitUntil(
            () => ((ShipControlState.Data)_client.WaitForComponent<ShipControlState>(ship)).Value.isBoosting, "the engines to be boosted");
        Assert.Equal(19, _islander.ItemsIn(_islander.Entity).Single(item => item.itemTypeId == "moonshine").amount);
    }

    [Fact]
    public void A_player_can_sit_on_a_stool()
    {
        EntityId stool = _client.WaitForEntity("StoolWood01");

        _client.Send(_islander.Entity, new InteractAgentState.Update().AddInteractWithObject(new InteractWithObject(stool, InteractVerb.Man)));

        _client.WaitUntil(() => Pilot.drivingEntityId == stool, "the player to sit");
        Assert.Equal(ControlVehicleType.Furniture, Pilot.controlType);
    }

    /// <summary>Without these the client does not show some parts, and its lift tool breaks on them.</summary>
    [Fact]
    public void Parts_have_what_the_client_needs_to_show_them()
    {
        EntityId instrument = _client.WaitForEntity("Altimeter");

        Assert.NotNull(_client.WaitForComponent<ShipPartVariationsSeedState>(instrument));
        Assert.NotNull(_client.WaitForComponent<ShipPartVariationsSeedState>(_client.WaitForEntity("StoolWood01")));
        Assert.NotNull(_client.WaitForComponent<IsTooDamagedToWorkState>(instrument));
    }

    [Fact]
    public void A_shard_makes_the_core_shake_people_off()
    {
        EntityId core = _client.WaitForEntity("CoreMain");
        EntityId ship = _client.WaitForEntity("ShipFrame");

        _client.Send(_islander.Entity, new InteractAgentState.Update().AddInteractWithObject(new InteractWithObject(core, InteractVerb.Activate)));

        _client.WaitUntil(
            () => ((ShipAtlasPulseState.Data)_client.WaitForComponent<ShipAtlasPulseState>(ship)).Value.activeTime == 10, "the pulse of the core");
        Assert.Equal(19, _islander.ItemsIn(_islander.Entity).Single(item => item.itemTypeId == "atlasShard").amount);
    }

    private PilotStateData Pilot => ((PilotState.Data)_client.WaitForComponent<PilotState>(_islander.Entity)).Value;

    private CraftingStationClientStateData StationOf(EntityId station) =>
        ((CraftingStationClientState.Data)_client.WaitForComponent<CraftingStationClientState>(station)).Value;

    private void Add(EntityId station, string itemType, CraftingSlotType slot) =>
        _client.Send(_islander.Entity, new PlayerCraftingInteractionState.Update().AddAddItemFromInventory(new AddItemFromInventory(
            station, _islander.ItemsIn(_islander.Entity).First(item => item.itemTypeId == itemType).itemId, 0, slot)));
}
