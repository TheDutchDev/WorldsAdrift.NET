using System.Text.Json;
using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.Items;

namespace WorldsAdrift.Application.World.Inventories;

/// <summary>
/// Reads the clothes from a character's appearance. In the world, the client only shows clothes that are worn in the inventory.
/// </summary>
internal static class ChosenClothes
{
    private static readonly WearableSlot[] Slots = [WearableSlot.Head, WearableSlot.Body, WearableSlot.Feet];
    private static readonly string[] Colors = ["PrimaryColor", "SecondaryColor", "TertiaryColor"];

    public static IReadOnlyList<ItemStack> Of(Character character, IItemCatalog catalog)
    {
        List<ItemStack> clothes = [];
        using JsonDocument cosmetics = JsonDocument.Parse(character.Details?.Appearance.Cosmetics ?? "{}");
        foreach (WearableSlot slot in Slots)
        {
            // Hair takes the place of headgear, but it is not an item.
            if (cosmetics.RootElement.TryGetProperty(slot.ToString(), out JsonElement cosmetic)
                && cosmetic.TryGetProperty("Id", out JsonElement id)
                && id.GetString() is { } itemType
                && catalog.Find(itemType) is { } type
                && type.Slot == slot)
            {
                clothes.Add(new ItemStack(type, Amount: 1, PropertiesOf(type, cosmetic)));
            }
        }

        return clothes;
    }

    private static Dictionary<string, string> PropertiesOf(ItemType type, JsonElement cosmetic)
    {
        Dictionary<string, string> properties = new(type.Properties);
        if (cosmetic.TryGetProperty("ColorProps", out JsonElement chosen))
        {
            foreach (string color in Colors)
            {
                if (chosen.TryGetProperty(color, out JsonElement value) && Channel(value, "a") > 0)
                {
                    properties[color] = $"#{Channel(value, "r"):X2}{Channel(value, "g"):X2}{Channel(value, "b"):X2}";
                }
            }
        }

        return properties;
    }

    private static byte Channel(JsonElement color, string name) =>
        color.TryGetProperty(name, out JsonElement value) ? (byte)Math.Round(Math.Clamp(value.GetDouble(), 0, 1) * byte.MaxValue) : (byte)0;
}
