using Bossa.Travellers.Interact;
using Bossa.Travellers.Items;
using Improbable;
using Improbable.Math;

namespace WorldsAdrift.EndToEnd;

public sealed class TreasureTests : IAsyncLifetime
{
    private const string Compass = "marauderCompass";
    private const string Prefab = "MarauderCompass";

    private readonly RunningServer _server = new(items: [Compass]);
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
    public void A_compass_leads_to_a_chest()
    {
        EntityId island = _client.WaitForEntity("949069116@Island");
        EntityId compass = _islander.Place(Compass, Prefab, island, new Coordinates(1, 500, 3));
        Coordinates target = StateOf(compass).target.Value;
        Assert.False(StateOf(compass).timeUntilSelfDestruct.HasValue);

        _islander.Open(compass, staysThere: false);
        _client.WaitUntil(() => _islander.ItemsIn(_islander.Entity).Any(item => item.itemTypeId == Compass), "the compass to be taken along");

        EntityId chest = _islander.Place(Compass, Prefab, island, target);
        Assert.True(StateOf(chest).timeUntilSelfDestruct.HasValue);
        Assert.Equal(InteractVerb.Inventory, Assert.Single(_islander.UseOf(chest).interactions).verb);
        Assert.NotEmpty(_islander.ItemsIn(chest));
    }

    private AtlasCompassChestStateData StateOf(EntityId compass) =>
        ((AtlasCompassChestState.Data)_client.WaitForComponent<AtlasCompassChestState>(compass)).Value;
}
