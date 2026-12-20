using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using WorldsAdrift.TestClient;

namespace WorldsAdrift.EndToEnd;

/// <summary>The complete server on a real port, because the game's library cannot use an in-memory connection.</summary>
public sealed class RunningServer : WebApplicationFactory<Program>
{
    private readonly string _dataDirectory = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));

    public RunningServer()
    {
        UseKestrel(0);
        StartServer();
    }

    public Uri Address => ClientOptions.BaseAddress;

    public async Task<LobbyVisit> VisitLobby(string name)
    {
        GameClient lobby = new(CreateClient());
        await lobby.LogIn($"steam-{name}");
        ClientCharacterData character = await lobby.CreateCharacter(name);
        (_, var authorisation) = await lobby.AuthoriseCharacter(character.characterUid!);
        return new LobbyVisit(character, authorisation["token"]!.ToString());
    }

    public WorldClient EnterWorld(LobbyVisit visit, byte streamCount = 1) =>
        new(Address, visit.Token, visit.Character.characterUid!, streamCount);

    protected override void ConfigureWebHost(IWebHostBuilder builder) => builder
        .UseSetting("Storage:CharacterFile", Path.Combine(_dataDirectory, "characters.json"))
        .UseSetting("Storage:InventoryFile", Path.Combine(_dataDirectory, "inventories.json"))
        .UseSetting("World:StartingItems:torch", "1")
        .UseSetting("World:HeartbeatInterval", "00:00:00.2");

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (Directory.Exists(_dataDirectory))
        {
            Directory.Delete(_dataDirectory, recursive: true);
        }
    }
}
