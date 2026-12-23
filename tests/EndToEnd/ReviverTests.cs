using Bossa.Travellers.Creatures;
using Bossa.Travellers.Player;
using Bossa.Travellers.Ship;
using Improbable;
using Improbable.Corelibrary.Transforms.Teleport;
using Improbable.Math;
using WorldsAdrift.Domain.Ships;

namespace WorldsAdrift.EndToEnd;

public sealed class ReviverTests : IDisposable
{
    private readonly RunningServer _server = new(directory => StoredDinghy.Write(directory, attached: [ShipPartKind.Reviver]));

    public void Dispose() => _server.Dispose();

    [Fact]
    public async Task A_registered_player_owns_the_ship_and_comes_back_aboard_without_the_backpack()
    {
        using WorldClient client = _server.EnterWorld(await _server.VisitLobby("Ayla"));
        Islander islander = new(client);
        EntityId ship = client.WaitForEntity("ShipFrame");
        bool isRegistered = false;
        bool seesDeathScreen = false;
        client.OnUpdate<RespawnState>(received =>
        {
            var update = (RespawnState.Update)received;
            isRegistered |= update.registeredToReviver.Count > 0;
            seesDeathScreen |= update.showDeathScreen.Any(screen => screen.reviverData.HasValue);
        });

        islander.Open(client.WaitForEntity("Respawner01"), staysThere: false);
        client.WaitUntil(() => isRegistered, "the registration");
        client.WaitUntil(() => OwnersOf(client, ship).reviverInfosCache.Count == 1, "the ship to have an owner");

        client.Send(islander.Entity, new ImpactState.Update().AddImpact(
            new Impact(new Vector3f(0, 0, 0), new EntityId(-1), 500, new EntityId(-1), SpeciesType.None)));
        client.WaitUntil(() => seesDeathScreen, "the death screen with the reviver");
        client.WaitUntil(() => client.Prefabs.ContainsValue("Bag"), "the bag with the belongings");
        Assert.DoesNotContain(islander.ItemsIn(islander.Entity), item => item.itemTypeId == "iron");

        client.Send(islander.Entity, new RespawnClientState.Update().AddRespawnAtPersonalReviver(new RespawnAtPersonalReviver(0)));
        client.WaitUntil(() => JourneyOf(client, islander.Entity).parent is { HasValue: true } parent && parent.Value.parentId == ship, "the way aboard");
    }

    private static ShipRegisteredCharactersStateData OwnersOf(WorldClient client, EntityId ship) =>
        ((ShipRegisteredCharactersState.Data)client.WaitForComponent<ShipRegisteredCharactersState>(ship)).Value;

    private static TeleportRequestStateData JourneyOf(WorldClient client, EntityId player) =>
        ((TeleportRequestState.Data)client.WaitForComponent<TeleportRequestState>(player)).Value;
}
