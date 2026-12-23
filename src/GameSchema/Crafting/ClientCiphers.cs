using System.Globalization;
using System.Text.Json;
using Bossa.Travellers.Materials;
using WorldsAdrift.Domain.Crafting;

namespace WorldsAdrift.GameSchema.Crafting;

/// <summary>Ciphers in the client's format, which is text for everything.</summary>
internal static class ClientCiphers
{
    /// <summary>What the client expects in a slot of a schematic. Without anything in it the slot is free.</summary>
    public static IReadOnlyDictionary<string, string> InSlot(Cipher? cipher) => cipher is null
        ? new Dictionary<string, string>()
        : new Dictionary<string, string>
        {
            ["stats"] = StatsOf(cipher),
            ["rarity"] = RarityOf(cipher),
            ["shipPartType"] = PartOf(cipher),
            ["itemTypeId"] = $"{cipher.Group}Cipher",
        };

    /// <summary>What the client expects of a cipher in an inventory.</summary>
    public static IReadOnlyDictionary<string, string> AsItem(Cipher cipher) => new Dictionary<string, string>
    {
        ["cipherStats"] = StatsOf(cipher),
        ["cipherRarity"] = RarityOf(cipher),
        ["cipherShipPartType"] = PartOf(cipher),
        ["overrideIconName"] = $"{cipher.MainStat}_{PartOf(cipher)}",
    };

    private static string StatsOf(Cipher cipher) => JsonSerializer.Serialize(cipher.Changes.Select(change => new Dictionary<string, string>
    {
        ["statName"] = change.Key,
        ["statModification"] = change.Value.ToString(CultureInfo.InvariantCulture),
    }));

    private static string RarityOf(Cipher cipher) => ((SchematicsRarity)(int)cipher.Rarity).ToString();

    /// <summary>The client's names are those of the groups, with a capital.</summary>
    private static string PartOf(Cipher cipher) => char.ToUpperInvariant(cipher.Group[0]) + cipher.Group[1..];
}
