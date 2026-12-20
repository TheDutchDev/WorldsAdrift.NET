using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace WorldsAdrift.TestClient;

/// <summary>Reads a character list the way the client's LobbySystem.RefreshCharactersFromJObject does.</summary>
public sealed class ClientLobby
{
    public ClientLobby(JObject response)
    {
        List<ClientCharacterData> all = JsonConvert.DeserializeObject<List<ClientCharacterData>>(response["characterList"]!.ToString())!;
        Reserved = [.. all.Where(data => !string.IsNullOrEmpty(data.characterUid) && data.Cosmetics is null)];
        Characters = [.. all.Except(Reserved)];
        SlotsCount = JsonConvert.DeserializeObject<int>(response["unlockedSlots"]!.ToString());
        HasMainCharacter = response.GetValue("hasMainCharacter")!.Value<bool>() && Reserved.All(data => string.IsNullOrEmpty(data.Name));
        HavenFinished = response.GetValue("havenFinished")!.Value<bool>();
    }

    public IReadOnlyList<ClientCharacterData> Characters { get; }

    public IReadOnlyList<ClientCharacterData> Reserved { get; }

    public int SlotsCount { get; }

    public bool HasMainCharacter { get; }

    public bool HavenFinished { get; }
}
