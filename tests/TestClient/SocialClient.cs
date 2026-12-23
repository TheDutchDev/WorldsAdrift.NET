using System.Net;
using Newtonsoft.Json.Linq;

namespace WorldsAdrift.TestClient;

/// <summary>Sends the requests of the game's crew and alliance screens, as one character.</summary>
public sealed class SocialClient(GameClient lobby, string uid)
{
    public string Uid { get; } = uid;

    /// <summary>Returns the data in the reply. The game does not accept anything but a success here.</summary>
    public async Task<JToken> Ask(HttpMethod method, string path, JObject? body = null)
    {
        JToken reply = await Send(method, path, body);
        return reply["success"]!.Value<bool>() ? reply["data"]! : throw new InvalidOperationException(reply.ToString());
    }

    /// <summary>Returns the whole reply. Refusals come with status 200 too.</summary>
    public async Task<JToken> Send(HttpMethod method, string path, JObject? body = null)
    {
        (HttpStatusCode status, JToken reply) = await lobby.SendAs(Uid, method, path, body);
        return status == HttpStatusCode.OK ? reply : throw new InvalidOperationException($"{status}: {reply}");
    }

    public async Task<HttpStatusCode> StatusAs(string character, HttpMethod method, string path) =>
        (await lobby.SendAs(character, method, path, body: null)).Status;
}
