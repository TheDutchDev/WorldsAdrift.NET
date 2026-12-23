using System.Net;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace WorldsAdrift.TestClient;

/// <summary>Sends the same requests as the game client: same paths, headers and bodies.</summary>
public sealed class GameClient(HttpClient http)
{
    private const string Build = "1.2.3";

    public string? Token { get; set; }

    public Task<(HttpStatusCode Status, JToken Body)> Authenticate(string steamId) => Send(HttpMethod.Post, "authenticate", new JObject
    {
        ["appId"] = "worlds",
        ["steamAppId"] = "322780",
        ["steamCredential"] = new JObject { ["platformId"] = "steam", ["secret"] = "ticket", ["userKey"] = steamId },
    });

    public async Task LogIn(string steamId) => Token = (await Authenticate(steamId)).Body["token"]!.Value<string>();

    public Task<(HttpStatusCode Status, JToken Body)> RequestCharacterList() => Send(HttpMethod.Get, $"characterList/{Build}/steam/1234");

    public Task<(HttpStatusCode Status, JToken Body)> ReserveSlot() => Send(HttpMethod.Post, $"reserveCharacterSlot/{Build}/steam/1234");

    public Task<(HttpStatusCode Status, JToken Body)> ReserveName(string uid, string name) =>
        Send(HttpMethod.Post, "player/reserveName", new JObject { ["screenName"] = name, ["characterUid"] = uid });

    public Task<(HttpStatusCode Status, JToken Body)> Save(ClientCharacterData character) =>
        Send(HttpMethod.Post, $"character/{Build}/steam/1234/{character.characterUid}", JObject.FromObject(character));

    public Task<(HttpStatusCode Status, JToken Body)> Delete(string uid) => Send(HttpMethod.Delete, $"character/{Build}/steam/1234/{uid}");

    public Task<(HttpStatusCode Status, JToken Body)> AuthoriseCharacter(string uid) =>
        Send(HttpMethod.Get, "authorizeCharacter", configure: request => request.Headers.Add("characterUid", uid));

    public Task<(HttpStatusCode Status, JToken Body)> Get(string path) => Send(HttpMethod.Get, path);

    /// <summary>Sends a request as one of the account's characters.</summary>
    public Task<(HttpStatusCode Status, JToken Body)> SendAs(string uid, HttpMethod method, string path, JObject? body) =>
        Send(method, path, body, request => request.Headers.Add("CharacterUid", uid));

    public async Task<ClientCharacterData> CreateCharacter(string name)
    {
        ClientCharacterData character = new ClientLobby((JObject)(await ReserveSlot()).Body).Reserved[0];
        character.Name = name;
        character.serverIdentifier = "local";
        character.isMale = true;
        character.UniversalColors = new ClientUniversalColors { HairColor = new ClientColor { r = 0.25f, a = 1f } };
        character.Cosmetics = new()
        {
            [ClientSlotType.Head] = Cosmetic("hair_dreads"),
            [ClientSlotType.Body] = Cosmetic("torso_squireVariantA"),
            [ClientSlotType.Feet] = Cosmetic("legs_boots"),
        };
        await Save(character);
        return character;
    }

    private static ClientItemData Cosmetic(string id) => new()
    {
        Id = id,
        Prefab = id,
        ColorProps = { ["PrimaryColor"] = new ClientColor { r = 1f, a = 1f } },
    };

    private async Task<(HttpStatusCode Status, JToken Body)> Send(
        HttpMethod method, string path, JObject? body = null, Action<HttpRequestMessage>? configure = null)
    {
        using HttpRequestMessage request = new(method, $"/{path}");
        if (Token is not null)
        {
            request.Headers.Add("Security", Token);
        }

        if (body is not null)
        {
            request.Content = new StringContent(body.ToString(Formatting.None), Encoding.UTF8, "application/json");
        }

        configure?.Invoke(request);
        using HttpResponseMessage response = await http.SendAsync(request);
        return (response.StatusCode, JToken.Parse(await response.Content.ReadAsStringAsync()));
    }
}
