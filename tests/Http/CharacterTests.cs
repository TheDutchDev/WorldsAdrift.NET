using System.Net;
using Newtonsoft.Json.Linq;
using WorldsAdrift.TestClient;

namespace WorldsAdrift.Http;

public sealed class CharacterTests : IAsyncLifetime
{
    private readonly ServerFactory _server = new();
    private readonly GameClient _client;

    public CharacterTests() => _client = new GameClient(_server.CreateClient());

    public Task InitializeAsync() => _client.LogIn("steam-1");

    [Fact]
    public async Task A_new_account_has_three_empty_slots()
    {
        ClientLobby lobby = await Lobby();

        Assert.Empty(lobby.Characters);
        Assert.Empty(lobby.Reserved);
        Assert.Equal(3, lobby.SlotsCount);
        Assert.False(lobby.HavenFinished);
        Assert.False(lobby.HasMainCharacter);
    }

    [Fact]
    public async Task A_reserved_slot_reaches_the_client_as_reserved()
    {
        (HttpStatusCode status, JToken body) = await _client.ReserveSlot();

        Assert.Equal(HttpStatusCode.OK, status);
        Assert.Single(new ClientLobby((JObject)body).Reserved);
    }

    [Fact]
    public async Task A_created_character_comes_back_exactly_as_saved()
    {
        ClientCharacterData created = await _client.CreateCharacter("Ayla");

        ClientLobby lobby = await Lobby();

        ClientCharacterData restored = Assert.Single(lobby.Characters);
        Assert.True(lobby.HasMainCharacter);
        Assert.Equal(created.characterUid, restored.characterUid);
        Assert.Equal("Ayla", restored.Name);
        Assert.Equal("local", restored.serverIdentifier);
        Assert.True(restored.isMale);
        Assert.Equal("hair_dreads", restored.Cosmetics![ClientSlotType.Head].Prefab);
        Assert.Equal(0.25f, restored.UniversalColors.HairColor.r);
    }

    [Fact]
    public async Task Deleting_a_character_removes_it()
    {
        ClientCharacterData created = await _client.CreateCharacter("Ayla");

        (HttpStatusCode status, JToken body) = await _client.Delete(created.characterUid!);

        Assert.Equal(HttpStatusCode.OK, status);
        Assert.Empty(new ClientLobby((JObject)body).Characters);
    }

    [Fact]
    public async Task A_fourth_character_is_refused_with_the_status_the_client_retries_on()
    {
        await _client.CreateCharacter("One");
        await _client.CreateCharacter("Two");
        await _client.CreateCharacter("Three");

        Assert.Equal(HttpStatusCode.BadRequest, (await _client.ReserveSlot()).Status);
    }

    [Fact]
    public async Task A_free_name_can_be_reserved()
    {
        string uid = await ReservedUid();

        Assert.Equal(HttpStatusCode.OK, (await _client.ReserveName(uid, "Ayla")).Status);
    }

    [Theory]
    [InlineData("AYLA", HttpStatusCode.Conflict)]
    [InlineData(" ", HttpStatusCode.BadRequest)]
    public async Task A_taken_or_blank_name_is_refused_with_a_reason(string name, HttpStatusCode expected)
    {
        await _client.CreateCharacter("Ayla");
        string uid = await ReservedUid();

        (HttpStatusCode status, JToken body) = await _client.ReserveName(uid, name);

        Assert.Equal(expected, status);
        Assert.NotEmpty(body["desc"]!.Value<string>()!);
    }

    [Fact]
    public async Task Saving_under_a_taken_name_is_refused()
    {
        await _client.CreateCharacter("Ayla");
        ClientCharacterData second = new ClientLobby((JObject)(await _client.ReserveSlot()).Body).Reserved[0];
        second.Name = "Ayla";
        second.serverIdentifier = "local";
        second.Cosmetics = [];

        Assert.Equal(HttpStatusCode.Conflict, (await _client.Save(second)).Status);
    }

    [Fact]
    public async Task Choosing_a_character_returns_a_token()
    {
        ClientCharacterData created = await _client.CreateCharacter("Ayla");

        (HttpStatusCode status, JToken body) = await _client.AuthoriseCharacter(created.characterUid!);

        Assert.Equal(HttpStatusCode.OK, status);
        Assert.True(body["success"]!.Value<bool>());
        Assert.NotEmpty(body["token"]!.Value<string>()!);
    }

    [Fact]
    public async Task The_token_for_a_chosen_character_can_delete_it()
    {
        ClientCharacterData created = await _client.CreateCharacter("Ayla");
        _client.Token = (await _client.AuthoriseCharacter(created.characterUid!)).Body["token"]!.Value<string>();

        Assert.Equal(HttpStatusCode.OK, (await _client.Delete(created.characterUid!)).Status);
    }

    [Fact]
    public async Task An_unknown_character_is_refused()
    {
        Assert.Equal(HttpStatusCode.NotFound, (await _client.AuthoriseCharacter("missing")).Status);
        Assert.Equal(HttpStatusCode.NotFound, (await _client.Delete("missing")).Status);
    }

    [Fact]
    public async Task Accounts_do_not_share_characters()
    {
        await _client.CreateCharacter("Ayla");
        await _client.LogIn("steam-2");

        Assert.Empty((await Lobby()).Characters);
    }

    public Task DisposeAsync() => _server.DisposeAsync().AsTask();

    private async Task<ClientLobby> Lobby() => new((JObject)(await _client.RequestCharacterList()).Body);

    private async Task<string> ReservedUid() =>
        new ClientLobby((JObject)(await _client.ReserveSlot()).Body).Reserved[0].characterUid!;
}
