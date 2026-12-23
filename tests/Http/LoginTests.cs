using System.Net;
using Newtonsoft.Json.Linq;
using WorldsAdrift.TestClient;

namespace WorldsAdrift.Http;

public sealed class LoginTests : IDisposable
{
    private readonly ServerFactory _server = new();
    private readonly GameClient _client;

    public LoginTests() => _client = new GameClient(_server.CreateClient());

    [Fact]
    public async Task Logging_in_returns_everything_the_client_reads()
    {
        (HttpStatusCode status, JToken body) = await _client.Authenticate("steam-1");

        Assert.Equal(HttpStatusCode.OK, status);
        Assert.True(body["success"]!.Value<bool>());
        Assert.NotEmpty(body["token"]!.Value<string>()!);
        Assert.NotNull(body["playerId"]!.Value<string>());
        Assert.NotNull(body["bossaId"]!.Value<string>());
    }

    [Fact]
    public async Task The_screen_name_is_empty_until_the_main_character_has_a_name()
    {
        Assert.Equal(string.Empty, (await _client.Authenticate("steam-1")).Body["screenName"]!.Value<string>());
        await _client.LogIn("steam-1");
        await _client.CreateCharacter("Ayla");

        Assert.Equal("Ayla", (await _client.Authenticate("steam-1")).Body["screenName"]!.Value<string>());
    }

    [Fact]
    public async Task An_unknown_token_is_refused_with_a_reason()
    {
        _client.Token = "unknown";

        (HttpStatusCode status, JToken body) = await _client.RequestCharacterList();

        Assert.Equal(HttpStatusCode.Unauthorized, status);
        Assert.NotEmpty(body["desc"]!.Value<string>()!);
    }

    [Fact]
    public async Task The_only_deployment_is_up()
    {
        (_, JToken body) = await _client.Get("deploymentStatus");

        (string key, ClientServerStatus? server) = Assert.Single(body.ToObject<Dictionary<string, ClientServerStatus>>()!);
        Assert.Equal(key, server.ServerIdentifier);
        Assert.Equal("up", server.Status);
        Assert.Equal("low", server.Population);
        Assert.NotEmpty(server.DisplayName!);
    }

    [Fact]
    public async Task The_release_notes_have_the_marks_that_the_client_looks_for()
    {
        string notes = await _server.CreateClient().GetStringAsync("clientReleaseNotes/0.3.32.0.1880");

        Assert.StartsWith("<size=14>", notes, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Every_client_version_is_accepted()
    {
        (_, JToken body) = await _client.Get("checkVersion/1.2.3");

        Assert.True(body["versionCheck"]!.Value<bool>());
    }

    public void Dispose() => _server.Dispose();
}
