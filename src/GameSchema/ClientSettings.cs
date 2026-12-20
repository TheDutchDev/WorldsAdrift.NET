using System.Text.Json;
using WorldsAdrift.Application.World;

namespace WorldsAdrift.GameSchema;

/// <summary>
/// The last version of the game contains its own end. From 26 July 2019 the cores of ships lift nothing any more, so that no ship
/// can leave the ground. This moves that day far into the future.
/// </summary>
internal sealed class ClientSettings : IClientSettings
{
    public IReadOnlyDictionary<string, string> Values { get; } = new Dictionary<string, string>
    {
        ["endOfTheWorldConfig"] = JsonSerializer.Serialize(new
        {
            IntroDateString = "2999-07-05T00:00:00.0000000Z",
            OutroDateString = "2999-07-26T00:00:00.0000000Z",
            ApocalypseDateString = "2999-07-26T20:00:00.0000000Z",
        }),
    };
}
