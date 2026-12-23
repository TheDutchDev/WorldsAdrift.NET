using Bossa.Travellers.Ancientrespawners;
using Bossa.Travellers.Biomes;
using Bossa.Travellers.Globaldata;
using Bossa.Travellers.Haventeleporter;
using Bossa.Travellers.Player;
using Improbable;
using Improbable.Corelibrary.Transforms.Teleport;

namespace WorldsAdrift.EndToEnd;

/// <summary>These use the whole map of the original world.</summary>
public sealed class ExploringTests
{
    [Fact]
    public async Task New_players_begin_on_Haven()
    {
        await using RunningServer server = new(hasWholeWorld: true);
        using WorldClient client = server.EnterWorld(await server.VisitLobby("Ayla"));

        EntityId player = client.WaitForEntity("Traveller");
        EntityId teleporter = client.WaitForEntity("HavenAncientRespawner");

        client.WaitForEntity("1431299145@Island");
        client.WaitForEntity("HavenRuinedShipRespawner");
        Assert.True(((NewPlayerState.Data)client.WaitForComponent<NewPlayerState>(player)).Value.isNewPlayer);
        client.WaitForComponent<HavenTeleporterState>(teleporter);
        client.WaitForComponent<AncientRespawnerState>(teleporter);
    }

    [Fact]
    public async Task The_client_learns_where_the_regions_are()
    {
        await using RunningServer server = new(hasWholeWorld: true);
        using WorldClient client = server.EnterWorld(await server.VisitLobby("Ayla"));

        EntityId global = client.WaitForEntity("GlobalEntity");
        var regions = (GlobalBiomeVoronoiCentresState.Data)client.WaitForComponent<GlobalBiomeVoronoiCentresState>(global);

        Assert.Equal(21, regions.Value.biomes.Count);
        Assert.Equal(21, regions.Value.respawnerCounts.Count);
        Assert.Equal(46, regions.Value.respawnerCounts.Sum());
        Assert.Equal(4, regions.Value.biomes.Select(region => region.biomeType).Distinct().Count());
    }

    [Fact]
    public async Task The_teleporter_takes_a_player_to_the_wilderness()
    {
        await using RunningServer server = new(hasWholeWorld: true);
        using WorldClient client = server.EnterWorld(await server.VisitLobby("Ayla"));
        Islander player = new(client);

        player.StandBy(client.WaitForEntity("HavenAncientRespawner"));
        client.ProcessFor(TimeSpan.FromSeconds(9));

        EntityId chamber = client.WaitForEntity("AncientRespawner");
        client.WaitUntil(
            () => ((TeleportRequestState.Data)client.WaitForComponent<TeleportRequestState>(player.Entity)).Value.request == 1,
            "the journey");
        Assert.Equal(
            BiomeType.Biome1,
            ((AncientRespawnerState.Data)client.WaitForComponent<AncientRespawnerState>(chamber)).Value.biomeType);
    }
}
