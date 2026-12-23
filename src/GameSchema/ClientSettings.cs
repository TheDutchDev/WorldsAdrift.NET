using System.Text.Json;
using WorldsAdrift.Application.World;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.GameSchema;

/// <summary>
/// The last version of the game contains its own end. From 26 July 2019 the cores of ships lift nothing any more, so that no ship
/// can leave the ground. This moves that day far into the future.
/// </summary>
internal sealed class ClientSettings(WorldOptions options) : IClientSettings
{
    private const string Yes = "true";
    private const string PeacefulTier = "PVE.BiomeEnabled.";

    /// <summary>All but the Badlands.</summary>
    private static readonly string[] PeacefulTiers = ["1", "2", "3"];

    /// <summary>What players cannot do to each other where there is peace.</summary>
    private static readonly string[] Forbidden =
    [
        "PVE.HostileShipInteractionsDisabled",
        "PVE.HostilePistolDamageDisabled",
        "PVE.HostileProjectileDamageDisabled",
        "PVE.HostileSwivelGunDamageDisabled",
        "PVE.HostilePlacementsDisabled",
    ];

    public IReadOnlyDictionary<string, string> Values { get; } = new Dictionary<string, string>(RulesOf(options.WarRules))
    {
        ["endOfTheWorldConfig"] = JsonSerializer.Serialize(new
        {
            IntroDateString = "2999-07-05T00:00:00.0000000Z",
            OutroDateString = "2999-07-26T00:00:00.0000000Z",
            ApocalypseDateString = "2999-07-26T20:00:00.0000000Z",
        }),
    };

    private static IEnumerable<KeyValuePair<string, string>> RulesOf(WarRules rules) => rules == WarRules.OnlyInTheBadlands
        ? [.. PeacefulTiers.Select(tier => KeyValuePair.Create(PeacefulTier + tier, Yes)), .. Forbidden.Select(rule => KeyValuePair.Create(rule, Yes))]
        : [];
}
