using System.Globalization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using WorldsAdrift.TestClient;

namespace WorldsAdrift.EndToEnd;

/// <summary>The complete server on a real port, because the game's library cannot use an in-memory connection.</summary>
public sealed class RunningServer : WebApplicationFactory<Program>
{
    public const int KnowledgePerDatabank = 200;
    public const string PlacedItemFile = "placed-items.json";
    public const string ShipFile = "ships.json";

    private readonly string _dataDirectory = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));

    /// <param name="prepare">Puts files in the data directory before the server starts.</param>
    public RunningServer(Action<string>? prepare = null)
    {
        prepare?.Invoke(_dataDirectory);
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
        .UseSetting("Storage:KnowledgeFile", Path.Combine(_dataDirectory, "knowledge.json"))
        .UseSetting("Storage:PlacedItemFile", Path.Combine(_dataDirectory, PlacedItemFile))
        .UseSetting("Storage:ShipFile", Path.Combine(_dataDirectory, ShipFile))
        .UseSetting("Storage:HullDesignFile", Path.Combine(_dataDirectory, "hull-designs.json"))
        .UseSetting("World:StartingItems:torch", "1")
        .UseSetting("World:StartingItems:pistol", "1")
        .UseSetting("World:StartingItems:pistolBullets", "5")
        .UseSetting("World:StartingItems:makeshiftStorage", "1")
        .UseSetting("World:StartingItems:campfire", "1")
        .UseSetting("World:StartingItems:craftingStation", "1")
        .UseSetting("World:StartingItems:shipyard", "1")
        .UseSetting("World:KnowledgePerDatabank", KnowledgePerDatabank.ToString(CultureInfo.InvariantCulture))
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
