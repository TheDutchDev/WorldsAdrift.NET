using System.IO.Compression;
using Bossa.Travellers.Devconsole;
using Bossa.Travellers.Inventory;
using Bossa.Travellers.Player;
using Bossa.Travellers.Refdata;
using Bossa.Travellers.Weather;
using Bossa.Travellers.World;
using Improbable.Corelib.Worker.Checkout;
using Improbable.Corelibrary.Activation;
using Improbable.Corelibrary.Transforms;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using WorldsAdrift.Application.World;
using WorldsAdrift.Domain.World;
using WorldsAdrift.TestClient;
using EntityId = Improbable.EntityId;

namespace WorldsAdrift.EndToEnd;

public sealed class EnteringTheWorldTests : IDisposable
{
    private const string Island = "949069116@Island";
    private const string Traveller = "Traveller";

    private readonly RunningServer _server = new();

    [Fact]
    public async Task The_player_and_island_appear()
    {
        using WorldClient client = _server.EnterWorld(await _server.VisitLobby("Ayla"));

        Assert.True(client.IsConnected);
        EntityId player = client.WaitForEntity(Traveller);

        Assert.Equal([Island, Traveller], client.LoadedPrefabs.Take(2));
        Assert.True(player.IsValid());
        Assert.True(client.WaitForEntity(Island).IsValid());
    }

    /// <summary>The game's scripts set up the player in the frame it appears in, and fail when a component comes later.</summary>
    [Fact]
    public async Task The_player_arrives_complete_without_asking_for_components()
    {
        using WorldClient client = _server.EnterWorld(await _server.VisitLobby("Ayla"));

        EntityId player = client.WaitForEntity(Traveller);

        Assert.Superset(new HashSet<uint> { 1080, 1086, 1097, 1109, 190002, 190602 }, client.ComponentsOf(player).ToHashSet());
        Assert.True(client.HasAuthority<InventoryModificationState>(player));
        Assert.True(client.HasAuthority<ReferenceDataRequestState>(player));
    }

    [Fact]
    public async Task The_player_has_the_name_and_appearance_made_in_the_lobby()
    {
        LobbyVisit visit = await _server.VisitLobby("Ayla");
        using WorldClient client = _server.EnterWorld(visit);
        EntityId player = client.WaitForEntity(Traveller);

        client.Want(player, [1086, 1088]);

        Assert.Equal("Ayla", ((PlayerName.Data)client.WaitForComponent<PlayerName>(player)).Value.name);
        var properties = (PlayerPropertiesState.Data)client.WaitForComponent<PlayerPropertiesState>(player);
        var character = JsonConvert.DeserializeObject<ClientCharacterData>(properties.Value.customisation["bossaNetCharacterData"])!;
        Assert.Equal(visit.Character.characterUid, character.characterUid);
        Assert.Equal("hair_dreads", character.Cosmetics![ClientSlotType.Head].Prefab);
        Assert.Equal(0.25f, character.UniversalColors.HairColor.r);
    }

    [Fact]
    public async Task The_player_becomes_active_once_the_client_is_ready_which_ends_the_loading_screen()
    {
        using WorldClient client = _server.EnterWorld(await _server.VisitLobby("Ayla"));
        EntityId player = client.WaitForEntity(Traveller);

        client.Want(player, [190002, 190000, 1150]);

        Assert.False(((Activated.Data)client.WaitForComponent<Activated>(player)).Value.isActive);
        client.WaitForAuthority<InventoryModificationState>(player);
        Assert.Equal(
            EntityLoadingControlData.EntityLoadingStates.Requested,
            ((EntityLoadingControl.Data)client.WaitForComponent<EntityLoadingControl>(player)).Value.loadedState);

        client.Send(player, new EntityLoadingResponse.Update().SetLoaded(true));

        client.WaitUntil(() => ((Activated.Data)client.WaitForComponent<Activated>(player)).Value.isActive, "the player to be active");
    }

    [Fact]
    public async Task The_player_starts_on_the_starting_island()
    {
        using WorldClient client = _server.EnterWorld(await _server.VisitLobby("Ayla"));
        EntityId player = client.WaitForEntity(Traveller);

        client.Want(player, [190602]);

        var transform = (TransformState.Data)client.WaitForComponent<TransformState>(player);
        WorldPosition arrival = _server.Services.GetRequiredService<GameWorld>().StartingIsland.Arrival;
        Assert.Equal(arrival.Y, transform.Value.localPosition.fixedPointValues[1] / 4096.0, tolerance: 0.01);
    }

    [Fact]
    public async Task Every_supported_component_can_be_read_by_the_game()
    {
        using WorldClient client = _server.EnterWorld(await _server.VisitLobby("Ayla"));
        client.WaitForEntity(Traveller);
        IComponentStore store = _server.Services.GetRequiredService<IComponentStore>();
        GameWorld world = _server.Services.GetRequiredService<GameWorld>();

        foreach (WorldEntity example in world.Entities.DistinctBy(entity => entity.GetType()).ToList())
        {
            EntityId entity = new(example.Id.Value);
            HashSet<uint> supported = [.. store.Snapshot(example).Select(component => component.Id.Value)];
            client.WaitUntil(() => client.Prefabs.ContainsKey(entity), example.Prefab.Name);

            client.Want(entity, supported);

            client.WaitUntil(() => supported.IsSubsetOf(client.ComponentsOf(entity)), $"all components of {example.Prefab.Name}");
            Assert.NotEmpty(supported);
        }
    }

    /// <summary>The game treats every entity with this component as a weather cell, and logs an error on every frame when two share a place.</summary>
    [Fact]
    public async Task Players_and_islands_are_not_weather_cells()
    {
        using WorldClient client = _server.EnterWorld(await _server.VisitLobby("Ayla"));
        EntityId player = client.WaitForEntity(Traveller);
        EntityId island = client.WaitForEntity(Island);
        uint weatherCell = WeatherCellState.ComponentId;

        client.Want(player, [weatherCell, 1086]);
        client.Want(island, [weatherCell, 190602]);
        client.WaitForComponent<PlayerName>(player);
        client.WaitForComponent<TransformState>(island);

        Assert.DoesNotContain(weatherCell, client.ComponentsOf(player));
        Assert.DoesNotContain(weatherCell, client.ComponentsOf(island));
    }

    /// <summary>In the legacy mode the game's generated code already handled the change before sending it.</summary>
    [Theory]
    [InlineData(true, 0)]
    [InlineData(false, 1)]
    public async Task The_game_never_handles_its_own_change_twice(bool legacyCallbacks, int timesReceived)
    {
        using WorldClient client = _server.EnterWorld(await _server.VisitLobby("Ayla"));
        EntityId player = client.WaitForEntity(Traveller);
        client.Want(player, [1086]);
        client.WaitForAuthority<InventoryModificationState>(player);
        List<EquipTool> equipped = [];
        client.OnUpdate<InventoryModificationState>(update => equipped.AddRange(((InventoryModificationState.Update)update).equipTool));

        client.Send(player, new InventoryModificationState.Update().AddEquipTool(new EquipTool(2)), legacyCallbacks);
        client.ProcessFor(TimeSpan.FromMilliseconds(500));

        Assert.Equal(timesReceived, equipped.Count);
    }

    [Fact]
    public async Task Players_get_the_character_they_logged_in_with_whatever_the_order()
    {
        LobbyVisit ayla = await _server.VisitLobby("Ayla");
        LobbyVisit bram = await _server.VisitLobby("Bram");
        using WorldClient second = _server.EnterWorld(bram);
        using WorldClient first = _server.EnterWorld(ayla);

        Assert.Equal("Ayla", NameOfPlayer(first));
        Assert.Equal("Bram", NameOfPlayer(second));
    }

    [Fact]
    public async Task The_games_default_of_32_parallel_streams_works()
    {
        using WorldClient client = _server.EnterWorld(await _server.VisitLobby("Ayla"), streamCount: 32);

        Assert.Equal("Ayla", NameOfPlayer(client));
    }

    [Fact]
    public async Task A_player_can_leave_and_come_back()
    {
        LobbyVisit visit = await _server.VisitLobby("Ayla");
        using (WorldClient client = _server.EnterWorld(visit))
        {
            client.WaitForEntity(Traveller);
        }

        using WorldClient returning = _server.EnterWorld(visit);

        Assert.Equal("Ayla", NameOfPlayer(returning));
    }

    [Fact]
    public async Task A_client_without_a_valid_token_is_refused()
    {
        LobbyVisit visit = await _server.VisitLobby("Ayla");

        using WorldClient intruder = _server.EnterWorld(visit with { Token = "made-up" });

        Assert.False(intruder.IsConnected);
    }

    [Fact]
    public async Task The_server_keeps_sending_heartbeats()
    {
        using WorldClient client = _server.EnterWorld(await _server.VisitLobby("Ayla"));
        EntityId player = client.WaitForEntity(Traveller);
        List<long> ticks = [];
        client.OnUpdate<DevelopmentConsoleState>(update => ticks.Add(((DevelopmentConsoleState.Update)update).gsimHealthCheckTick.Value));

        client.Want(player, [1006]);

        client.WaitUntil(() => ticks.Count >= 2, "two heartbeats");
        Assert.True(ticks[1] > ticks[0]);
    }

    [Fact]
    public async Task Requested_reference_data_describes_items_and_schematics()
    {
        using WorldClient client = _server.EnterWorld(await _server.VisitLobby("Ayla"));
        EntityId player = client.WaitForEntity(Traveller);
        client.Want(player, [1097]);
        client.WaitForAuthority<ReferenceDataRequestState>(player);
        ReferenceDataState.Update? answer = null;
        client.OnUpdate<ReferenceDataState>(update => answer = (ReferenceDataState.Update)update);

        client.Send(player, new ReferenceDataRequestState.Update().AddRequestReferenceData(new RequestReferenceData(compress: true)));
        client.WaitUntil(() => answer is not null, "reference data");

        string items = Decompress(Assert.Single(answer!.inventoryDataSent).compressedData);
        Assert.Contains("\"itemTypeId\":\"gauntlet_build\"", items);
        Assert.Contains("\"itemTypeId\":\"iron\"", items);
        Assert.Contains("\"torch\":{\"schematicId\":\"torch\"", Decompress(Assert.Single(answer.schematicDataSent).compressedData));
        Assert.Single(answer.scrapItemDescriptionsSent);
        Assert.Single(answer.steamInvBundlesDescriptionsSent);
        Assert.Single(answer.resourceDescriptionsSent);
    }

    public void Dispose() => _server.Dispose();

    private static string NameOfPlayer(WorldClient client)
    {
        EntityId player = client.WaitForEntity(Traveller);
        client.Want(player, [1086]);
        return ((PlayerName.Data)client.WaitForComponent<PlayerName>(player)).Value.name;
    }

    private static string Decompress(byte[] compressed)
    {
        using StreamReader reader = new(new GZipStream(new MemoryStream(compressed), CompressionMode.Decompress));
        return reader.ReadToEnd();
    }
}
