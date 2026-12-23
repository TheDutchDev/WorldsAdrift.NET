using System.Globalization;

namespace WorldsAdrift.Domain.Items;

/// <summary>How long gear lasts. The names of the properties, and the unit of a second of use, are those of the client.</summary>
public static class Durability
{
    private const string Property = "health";

    /// <summary>In seconds of use, or null when it lasts forever.</summary>
    public static int? Left(ItemStack stack) =>
        stack.Properties.TryGetValue(Property, out string? health) && float.TryParse(health, CultureInfo.InvariantCulture, out float left)
            ? (int)left
            : null;

    /// <summary>What remains after a time of use, or null when it breaks.</summary>
    public static ItemStack? Wear(ItemStack stack, int seconds)
    {
        if (Left(stack) is not { } left)
        {
            return stack;
        }

        return left <= seconds
            ? null
            : stack with
            {
                Properties = new Dictionary<string, string>(stack.Properties)
                {
                    [Property] = (left - seconds).ToString(CultureInfo.InvariantCulture),
                },
            };
    }
}
