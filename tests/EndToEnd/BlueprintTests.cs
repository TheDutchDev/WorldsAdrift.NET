using Bossa.Travellers.Craftingstation;
using Bossa.Travellers.Player;
using Improbable;
using Improbable.Collections;

namespace WorldsAdrift.EndToEnd;

public sealed class BlueprintTests : IAsyncLifetime
{
    private const string Name = "My ship";

    private readonly RunningServer _server = new(directory => StoredDinghy.Write(directory));
    private WorldClient _client = null!;
    private Islander _islander = null!;

    public async Task InitializeAsync()
    {
        _client = _server.EnterWorld(await _server.VisitLobby("Ayla"));
        _islander = new Islander(_client);
        _client.WaitForAuthority<PlayerShipBlueprintInteractionState>(_islander.Entity);
    }

    public Task DisposeAsync()
    {
        _client.Dispose();
        _server.Dispose();
        return Task.CompletedTask;
    }

    [Fact]
    public void A_ship_can_be_saved_and_built_again_in_another_shipyard()
    {
        EntityId yard = _client.WaitForEntity("Shipyard");
        _islander.Open(yard);
        Assert.Equal([Name], Ask(new PlayerShipBlueprintInteractionState.Update().AddSaveBlueprint(new SaveBlueprint(yard, Name))));

        EntityId other = _islander.Place("shipyard", "Shipyard");
        _islander.Open(other);
        Ask(new PlayerShipBlueprintInteractionState.Update().AddSetBlueprintId(new SetShipBlueprint(other, new Option<string>(Name))));
        Assert.Equal(Name, OrderAt(other).blueprintId.Value);
        Assert.All(OrderAt(other).schematics, line => Assert.True(line.error.HasValue));

        Ask(new PlayerShipBlueprintInteractionState.Update().AddAutofillBlueprint(new AutoFillBlueprint(other)));
        Assert.All(OrderAt(other).schematics, line => Assert.False(line.error.HasValue));

        Ask(new PlayerShipBlueprintInteractionState.Update().AddStartCrafting(new StartCraftingShipBlueprint(other)));
        Assert.True(OrderAt(other).isCrafting);
    }

    private ShipBlueprintCraftingStateData OrderAt(EntityId yard) =>
        ((ShipBlueprintCraftingState.Data)_client.WaitForComponent<ShipBlueprintCraftingState>(yard)).Value;

    /// <summary>Returns the names of the blueprints that the server answers with.</summary>
    private IReadOnlyList<string> Ask(PlayerShipBlueprintInteractionState.Update request)
    {
        GsimShipBlueprintInteractionState.Update? answer = null;
        _client.OnUpdate<GsimShipBlueprintInteractionState>(update => answer = (GsimShipBlueprintInteractionState.Update)update);
        _client.Send(_islander.Entity, request);
        _client.WaitUntil(() => answer is not null, "the answer about blueprints");
        Assert.Empty(answer!.error);
        return [.. answer.shipBlueprintList.Value.Value.availableBlueprints];
    }
}
