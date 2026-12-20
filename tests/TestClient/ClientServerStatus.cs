using Newtonsoft.Json;

namespace WorldsAdrift.TestClient;

/// <summary>Mirrors the client's ServerStatusRecord.</summary>
public sealed class ClientServerStatus
{
    [JsonProperty("name")]
    public string? DisplayName;

    [JsonProperty("server")]
    public string? ServerIdentifier;

    [JsonProperty("status")]
    public string? Status;

    [JsonProperty("population")]
    public string? Population;
}
