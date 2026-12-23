using System.Globalization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using WorldsAdrift.Domain.World.Islands;
using WorldsAdrift.TestClient;

namespace WorldsAdrift.EndToEnd;

/// <summary>The complete server on a real port, because the game's library cannot use an in-memory connection.</summary>
public sealed class RunningServer : WebApplicationFactory<Program>
{
    public const int KnowledgePerDatabank = 700;
    public const string PlacedItemFile = "placed-items.json";
    public const string LoreFile = "lore.json";
    public const string ShipFile = "ships.json";

    private readonly bool _hasWholeWorld;
    private readonly IReadOnlyList<string> _items;
    private readonly int _amount;
    private readonly string _dataDirectory = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));

    /// <param name="prepare">Puts files in the data directory before the server starts.</param>
    /// <param name="hasWholeWorld">Whether to use the original map instead of a single island.</param>
    /// <param name="items">What new players have besides the usual items.</param>
    /// <param name="amount">How many of each of those.</param>
    public RunningServer(
        Action<string>? prepare = null, bool hasWholeWorld = false, IReadOnlyList<string>? items = null, int amount = 1)
    {
        _items = items ?? [];
        _amount = amount;
        _hasWholeWorld = hasWholeWorld;
        prepare?.Invoke(_dataDirectory);
        UseKestrel();
        StartServer();
    }

    public Uri Address => ClientOptions.BaseAddress;

    public async Task<LobbyVisit> VisitLobby(string name)
    {
        GameClient lobby = new(CreateClient());
        await lobby.LogIn($"steam-{name}");
        ClientCharacterData character = await lobby.CreateCharacter(name);
        (_, var authorisation) = await lobby.AuthoriseCharacter(character.characterUid!);
        return new LobbyVisit(character, authorisation["token"]!.ToString(), new SocialClient(lobby, character.characterUid!));
    }

    public WorldClient EnterWorld(LobbyVisit visit, byte streamCount = 1) =>
        new(Address, visit.Token, visit.Character.characterUid!, streamCount);

    /// <summary>The port is a setting, because the factory's own option for it can come too late: the server may be starting already.</summary>
    protected override void ConfigureWebHost(IWebHostBuilder builder) => _items
        .Aggregate(builder, (host, item) => host.UseSetting($"World:StartingItems:{item}", _amount.ToString(CultureInfo.InvariantCulture)))
        .UseSetting(WebHostDefaults.ServerUrlsKey, "http://127.0.0.1:0")
        .UseSetting("Storage:CharacterFile", Path.Combine(_dataDirectory, "characters.json"))
        .UseSetting("Storage:InventoryFile", Path.Combine(_dataDirectory, "inventories.json"))
        .UseSetting("Storage:KnowledgeFile", Path.Combine(_dataDirectory, "knowledge.json"))
        .UseSetting("Storage:PlacedItemFile", Path.Combine(_dataDirectory, PlacedItemFile))
        .UseSetting("Storage:ShipFile", Path.Combine(_dataDirectory, ShipFile))
        .UseSetting("Storage:BlueprintFile", Path.Combine(_dataDirectory, "blueprints.json"))
        .UseSetting("Storage:HullDesignFile", Path.Combine(_dataDirectory, "hull-designs.json"))
        .UseSetting("Storage:WhereaboutsFile", Path.Combine(_dataDirectory, "whereabouts.json"))
        .UseSetting("Storage:BagFile", Path.Combine(_dataDirectory, "bags.json"))
        .UseSetting("Storage:LoreFile", Path.Combine(_dataDirectory, LoreFile))
        .UseSetting("Storage:QuestFile", Path.Combine(_dataDirectory, "quests.json"))
        .UseSetting("Storage:NoteFile", Path.Combine(_dataDirectory, "notes.json"))
        .UseSetting("Storage:SocialFile", Path.Combine(_dataDirectory, "social.json"))
        .UseSetting("World:StartingItems:iron", "600")
        .UseSetting("World:StartingItems:lead", "300")
        .UseSetting("World:StartingItems:gold", "50")
        .UseSetting("World:StartingItems:oak", "300")
        .UseSetting("World:StartingItems:ash", "200")
        .UseSetting("World:StartingItems:fuel", "300")
        .UseSetting("World:StartingItems:plantFiber", "60")
        .UseSetting("World:StartingItems:atlasShard", "20")
        .UseSetting("World:StartingItems:torch", "1")
        .UseSetting("World:StartingItems:pistol", "1")
        .UseSetting("World:StartingItems:pistolBullets", "5")
        .UseSetting("World:StartingItems:makeshiftStorage", "1")
        .UseSetting("World:StartingItems:campfire", "1")
        .UseSetting("World:StartingItems:craftingStation", "1")
        .UseSetting("World:StartingItems:shipyard", "1")
        .UseSetting("World:KnowledgeMultiplier", "10")
        .UseSetting("World:HeartbeatInterval", "00:00:00.2")
        .ConfigureTestServices(services =>
        {
            if (!_hasWholeWorld)
            {
                services.AddSingleton<IWorldAtlas, OneIsland>();
            }
        });

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (Directory.Exists(_dataDirectory))
        {
            Directory.Delete(_dataDirectory, recursive: true);
        }
    }
}
