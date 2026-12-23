using Bossa.Travellers.Creatures;
using Bossa.Travellers.Player;
using Improbable.Corelib.Math;
using Improbable.Corelibrary.Activation;
using Improbable.Corelibrary.Math;
using Improbable.Corelibrary.Transforms;
using Improbable.Corelibrary.Transforms.Teleport;
using Improbable.Math;
using Microsoft.Extensions.DependencyInjection;
using WorldsAdrift.Domain.World;
using EntityId = Improbable.EntityId;
using HealthState = Bossa.Travellers.Player.HealthState;
using HealthStateData = Bossa.Travellers.Player.HealthStateData;

namespace WorldsAdrift.EndToEnd;

public sealed class SurvivingTests : IDisposable
{
    private readonly RunningServer _server = new();

    [Fact]
    public async Task A_player_who_falls_too_hard_dies_and_comes_back()
    {
        using WorldClient client = _server.EnterWorld(await _server.VisitLobby("Ayla"));
        EntityId player = client.WaitForEntity("Traveller");
        client.WaitForAuthority<ImpactState>(player);
        bool seesDeathScreen = false;
        client.OnUpdate<RespawnState>(update => seesDeathScreen |= ((RespawnState.Update)update).showDeathScreen.Count > 0);

        client.Send(player, new ImpactState.Update().AddImpact(
            new Impact(new Vector3f(0, 0, 0), new EntityId(-1), 500, new EntityId(-1), SpeciesType.None)));
        client.WaitUntil(() => seesDeathScreen, "the death screen");
        Assert.False(HealthOf(client, player).alive);

        client.Send(player, new RespawnClientState.Update().AddRespawnAtNearestAncientRespawner(new RespawnAtNearestAncientRespawner(0)));
        client.WaitUntil(() => HealthOf(client, player).alive, "the player to live again");
        Assert.Equal(200, HealthOf(client, player).health);
        TeleportRequestStateData journey = ((TeleportRequestState.Data)client.WaitForComponent<TeleportRequestState>(player)).Value;
        WorldPosition arrival = _server.Services.GetRequiredService<GameWorld>().StartingIsland.Arrival;
        Assert.Equal((1, new Vector3d(arrival.X, arrival.Y, arrival.Z)), (journey.request, journey.localPosition.Value));
        Assert.True(RevivalOf(client, player).waitingRespawn);
        Assert.False(IsActive(client, player));

        client.Send(player, new RespawnClientState.Update().AddRespawnDone(new RespawnDone(client.WaitForEntity("949069116@Island"))));
        client.WaitUntil(() => !RevivalOf(client, player).waitingRespawn, "the player to wake up");
        client.WaitUntil(() => IsActive(client, player), "the loading screen to end");
    }

    [Fact]
    public async Task Others_see_where_a_player_walks()
    {
        using WorldClient walker = _server.EnterWorld(await _server.VisitLobby("Ayla"));
        EntityId player = walker.WaitForEntity("Traveller");
        walker.WaitForAuthority<TransformState>(player);
        using WorldClient watcher = _server.EnterWorld(await _server.VisitLobby("Bram"));
        watcher.WaitUntil(() => watcher.Prefabs.ContainsKey(player), "the other player");

        walker.Send(player, new TransformState.Update().SetLocalPosition(new FixedPointVector3([4 * 4096, -30 * 4096, 2 * 4096])));

        watcher.WaitUntil(
            () => ((TransformState.Data)watcher.WaitForComponent<TransformState>(player)).Value.localPosition.fixedPointValues.SequenceEqual([4 * 4096, -30 * 4096, 2 * 4096]),
            "the player to move");
    }

    public void Dispose() => _server.Dispose();

    private static bool IsActive(WorldClient client, EntityId player) =>
        ((Activated.Data)client.WaitForComponent<Activated>(player)).Value.isActive;

    private static HealthStateData HealthOf(WorldClient client, EntityId player) =>
        ((HealthState.Data)client.WaitForComponent<HealthState>(player)).Value;

    private static RespawnStateData RevivalOf(WorldClient client, EntityId player) =>
        ((RespawnState.Data)client.WaitForComponent<RespawnState>(player)).Value;
}
