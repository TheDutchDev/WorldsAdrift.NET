using System.Numerics;
using System.Text.Json;
using Bossa.Travellers.Craftingstation;
using Bossa.Travellers.Items;
using Bossa.Travellers.Motion.Prediction;
using Bossa.Travellers.Player;
using Bossa.Travellers.Ship;
using Improbable;
using Improbable.Corelibrary.Transforms;
using Improbable.Math;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.Ships;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Placed;
using WorldsAdrift.Domain.World.Ships;
using WorldsAdrift.Persistence;
using WorldsAdrift.Persistence.Catalogue;
using EntityId = Improbable.EntityId;

namespace WorldsAdrift.EndToEnd;

public sealed class ShipbuildingTests : IAsyncLifetime
{
    private static readonly ShipPartCatalog Parts = new();

    private readonly RunningServer _server = new(directory => StoredDinghy.Write(directory, loose: [ShipPartKind.Helm, ShipPartKind.Panel]));
    private WorldClient _client = null!;
    private Islander _islander = null!;

    public async Task InitializeAsync()
    {
        _client = _server.EnterWorld(await _server.VisitLobby("Ayla"));
        _islander = new Islander(_client);
        _client.WaitForAuthority<ShipHullAgentClientState>(_islander.Entity);
    }

    public Task DisposeAsync()
    {
        _client.Dispose();
        _server.Dispose();
        return Task.CompletedTask;
    }

    [Fact]
    public void A_hull_can_be_chosen_redrawn_and_built()
    {
        _client.WaitForEntity("Shipyard"); // The other one holds a ship.
        EntityId yard = _islander.Place("shipyard", "Shipyard");
        _islander.Open(yard);
        ShipHullSchematicData first = Agent.schematics[0];
        ShipHullSchematicData second = Agent.schematics[1];

        Ask(id => new ShipHullAgentClientState.Update().AddLoadSchematic(new LoadSchematic(0, yard, id)));
        Assert.Equal((true, 0, false), (Editor(yard).active, Editor(yard).slotId, Editor(yard).modified));
        JsonElement schematic = JsonDocument.Parse(Station(yard).clientSchematicId).RootElement;
        Assert.Equal(Convert.ToBase64String(first.data), schematic.GetProperty("hullData").GetString());

        _client.Send(_islander.Entity, new ShipHullAgentClientState.Update().AddStartEditingSchematic(new StartEditingSchematic(yard)));
        _client.WaitUntil(() => Agent.editorId == yard, "the hull editor");
        Ask(id => new ShipHullAgentClientState.Update().AddUpdateShip(
            new UpdateShip(second.beamsLength, second.numberOfDecks, second.data, yard, id)));
        Assert.True(Editor(yard).modified);
        bool isWindowOpen = false;
        _client.OnUpdate<CraftingStationClientState>(update =>
            isWindowOpen |= ((CraftingStationClientState.Update)update).playerStartCrafting.Count > 0);
        _client.Send(_islander.Entity, new ShipHullAgentClientState.Update().AddStopEditingSchematic(new StopEditingSchematic(yard)));
        _client.WaitUntil(() => isWindowOpen, "the window to open again");
        Ask(id => new ShipHullAgentClientState.Update().AddSaveSchematic(new SaveSchematic(0, yard, id)));
        Assert.Equal(second.data, Agent.schematics[0].data);
        Assert.False(Editor(yard).modified);

        Ask(id => new ShipHullAgentClientState.Update().AddLoadSchematic(new LoadSchematic(2, yard, id)));
        Fill(yard, "iron", slot: 0);
        Fill(yard, "oak", slot: 1);
        bool isStarted = false;
        _client.OnUpdate<CraftingStationClientState>(update =>
            isStarted |= ((CraftingStationClientState.Update)update).craftingStarted.Count > 0);
        _client.Send(_islander.Entity, new PlayerCraftingInteractionState.Update().AddStartCrafting(new StartCrafting(yard)));
        _client.WaitUntil(() => isStarted, "the shipyard to start");
    }

    /// <summary>Until then, the client covers the shipyard with a loading screen.</summary>
    [Fact]
    public void The_shipyard_answers_what_blueprints_there_are()
    {
        List<GsimShipBlueprintInteractionState.Update> answers = [];
        _client.OnUpdate<GsimShipBlueprintInteractionState>(update => answers.Add((GsimShipBlueprintInteractionState.Update)update));

        _client.Send(_islander.Entity, new PlayerShipBlueprintInteractionState.Update().AddRefreshBlueprints(default));

        _client.WaitUntil(() => answers.Count > 0, "the blueprints");
        Assert.False(answers[0].busy.Value);
        Assert.Empty(answers[0].shipBlueprintList.Value.Value.availableBlueprints);
        Assert.Empty(answers[0].error);
    }

    [Fact]
    public void A_stored_ship_comes_back_complete()
    {
        EntityId ship = _client.WaitForEntity("ShipFrame");
        EntityId deck = _client.WaitForEntity(DeckType.Prefab);

        TransformStateData transform = ((TransformState.Data)_client.WaitForComponent<TransformState>(deck)).Value;
        Assert.Equal(ship, transform.parent.Value.parentId);
        Assert.Equal(ship, ((ShipRootState.Data)_client.WaitForComponent<ShipRootState>(deck)).Value.shipRoot.Value);
        Assert.Equal(3, ((ShipDeckState.Data)_client.WaitForComponent<ShipDeckState>(deck)).Value.vertices.Count);
        Assert.NotEmpty(((CustomShipHullState.Data)_client.WaitForComponent<CustomShipHullState>(ship)).Value.hullData);
        Assert.True(((SSPPredictedMotionState.Data)_client.WaitForComponent<SSPPredictedMotionState>(ship)).Value.latestControlPoint.HasValue);
        Assert.True(((DockableState.Data)_client.WaitForComponent<DockableState>(ship)).Value.docked);
    }

    /// <summary>The client can only aim at the tiles of a panel.</summary>
    /// <summary>Clients draw the beams like a blueprint and let players fall through them as long as this is not negative.</summary>
    [Fact]
    public void A_finished_frame_does_not_dissolve()
    {
        var state = (ReclaimableState.Data)_client.WaitForComponent<ReclaimableState>(_client.WaitForEntity("ShipFrame"));

        Assert.True(state.Value.timeTillReclaim < 0);
    }

    [Fact]
    public void A_loose_panel_can_be_touched()
    {
        var panel = (ShipPanelState.Data)_client.WaitForComponent<ShipPanelState>(_client.WaitForEntity("Panel01"));

        Assert.Equal((3, 3, 9), (panel.Value.collidersW, panel.Value.collidersH, panel.Value.colliders.Count));
        Assert.All(panel.Value.colliders, tile => Assert.True(tile.localScale.X > 0 && tile.localScale.Y > 0 && tile.localScale.Z > 0));
    }

    [Fact]
    public void A_helm_can_be_put_on_the_deck()
    {
        EntityId yard = _client.WaitForEntity("Shipyard");
        EntityId helm = _client.WaitForEntity(HelmType.Prefab);
        EntityId deck = _client.WaitForEntity(DeckType.Prefab);
        EntityId ship = _client.WaitForEntity("ShipFrame");
        _islander.Open(yard);

        _client.Send(_islander.Entity, new PlacementToolPlayerState.Update().AddPickedUpEntityEvent(
            new PickedUpEvent(helm, new Coordinates(0, 0, 0))));
        _client.WaitUntil(() => Carried == helm, "the lift tool to take the helm");

        _client.Send(_islander.Entity, new PlacementToolPlayerState.Update().AddDroppedEntityEvent(default));
        _client.Send(_islander.Entity, new PlacementToolPlayerState.Update().AddPickedUpEntityEvent(
            new PickedUpEvent(deck, new Coordinates(0, 0, 0))));
        _client.WaitUntil(() => Carried == deck, "the lift tool to take the deck instead");

        _client.Send(_islander.Entity, new PlacementToolPlayerState.Update().AddPickedUpEntityEvent(
            new PickedUpEvent(helm, new Coordinates(0, 0, 0))));
        _client.WaitUntil(() => Carried == helm, "the lift tool to take the helm again");
        _client.Send(_islander.Entity, new BuilderState.Update().AddPlacePart(new PlacePart(
            deck,
            ship,
            new Coordinates(0, 0, 0),
            new Vector3f(0, 1, 0),
            new Vector3f(1, 1, 1),
            Improbable.Corelib.Math.Quaternion.Identity,
            [],
            new Vector3f(0, 2, 0),
            Improbable.Corelib.Math.Quaternion.Identity)));

        _client.WaitUntil(() => PartOf(helm).attached, "the helm to be attached");
        Assert.Equal(deck, PartOf(helm).attachedTo);
        _client.WaitUntil(
            () => ((ShipPartCountState.Data)_client.WaitForComponent<ShipPartCountState>(ship)).Value.shipPartCountData.attachedHelmCount == 1,
            "the ship to have a helm");
    }

    private static ShipPartType DeckType => Parts.Parts.First(part => part.Kind == ShipPartKind.Deck);

    private static ShipPartType HelmType => Parts.Parts.First(part => part.Kind == ShipPartKind.Helm);

    private ShipHullAgentStateData Agent =>
        ((ShipHullAgentState.Data)_client.WaitForComponent<ShipHullAgentState>(_islander.Entity)).Value;

    private EntityId Carried =>
        ((BuilderServerState.Data)_client.WaitForComponent<BuilderServerState>(_islander.Entity)).Value.carryingPart;

    private ShipHullEditorStateData Editor(EntityId yard) =>
        ((ShipHullEditorState.Data)_client.WaitForComponent<ShipHullEditorState>(yard)).Value;

    private CraftingStationClientStateData Station(EntityId yard) =>
        ((CraftingStationClientState.Data)_client.WaitForComponent<CraftingStationClientState>(yard)).Value;

    private ShipPartStateData PartOf(EntityId part) =>
        ((ShipPartState.Data)_client.WaitForComponent<ShipPartState>(part)).Value;

    private void Fill(EntityId yard, string itemType, int slot)
    {
        foreach (int item in _islander.ItemsIn(_islander.Entity).Where(item => item.itemTypeId == itemType).Select(item => item.itemId).ToArray())
        {
            _client.Send(_islander.Entity, new PlayerCraftingInteractionState.Update().AddAddItemFromInventory(
                new AddItemFromInventory(yard, item, slot, CraftingSlotType.Main)));
        }

        _client.WaitUntil(() => Station(yard).slottedMaterials[slot].amount > 0, "the materials");
    }

    /// <summary>Waits until the shipyard answers that it is done.</summary>
    private void Ask(Func<int, ShipHullAgentClientState.Update> create)
    {
        const int number = 42;
        bool? isDone = null;
        _client.OnUpdate<ShipHullEditorState>(update =>
        {
            foreach (ShipHullRequestResponse answer in ((ShipHullEditorState.Update)update).requestResponse)
            {
                isDone ??= answer.success;
            }
        });
        _client.Send(_islander.Entity, create(number));
        _client.WaitUntil(() => isDone is not null, "the answer of the shipyard");
        Assert.True(isDone);
    }
}
