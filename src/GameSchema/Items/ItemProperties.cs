using System.Globalization;
using Improbable.Collections;
using WorldsAdrift.Domain.Crafting;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.GameSchema.Crafting;

namespace WorldsAdrift.GameSchema.Items;

/// <summary>What the client wants to know about one stack, besides its type.</summary>
internal static class ItemProperties
{
    private const string UnknownIcon = "Utility";

    /// <summary>The pictures on schematics, by the group of the schematic.</summary>
    private static readonly Dictionary<string, string> SchematicIcons = new()
    {
        ["engine"] = "engine",
        ["wing"] = "wing",
        ["cannon"] = "cannon",
        ["swivelGun"] = "swivelGun",
        ["communications"] = "Communications",
        ["cooking"] = "Cooking",
        ["clothing"] = "Clothing - Chest",
        ["crafting"] = "Crafting Components",
        ["firstAid"] = "First Aid",
        ["flightInstruments"] = "Flight Instruments",
        ["furniture"] = "Furniture",
        ["sails"] = "Sails",
        ["shipDecoration"] = "Decoration",
        ["shipsHelm"] = "Helms",
        ["skyCore"] = "Sky Core",
        ["storage"] = "Storage",
        ["structural"] = "Structural",
        ["weapons"] = "Weapons",
    };

    public static Map<string, string> Of(ItemStack stack)
    {
        Map<string, string> properties = new(stack.Properties);
        if (stack.Schematic is { } schematic)
        {
            properties["schematicJSON"] = ClientSchematics.ReferenceTo(schematic);
            properties["overrideIconName"] = $"Tier{(int)RarityOf(schematic) + 1}_{SchematicIcons.GetValueOrDefault(schematic.Group, UnknownIcon)}";
        }

        foreach ((string name, string value) in stack.Cipher is { } cipher ? ClientCiphers.AsItem(cipher) : new Dictionary<string, string>())
        {
            properties[name] = value;
        }

        if (stack.Lore is { } piece)
        {
            properties["title"] = piece.Title;
            properties["pieceNumber"] = piece.Number.ToString(CultureInfo.InvariantCulture);
        }

        return properties;
    }

    public static int RarityOf(ItemStack stack) => stack switch
    {
        { Schematic: { } schematic } => (int)RarityOf(schematic),
        { Cipher: { } cipher } => (int)cipher.Rarity,
        _ => stack.Type.Rarity,
    };

    private static Rarity RarityOf(Schematic schematic) => schematic.Design?.Rarity ?? Rarity.Common;
}
