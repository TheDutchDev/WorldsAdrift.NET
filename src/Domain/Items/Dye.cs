namespace WorldsAdrift.Domain.Items;

/// <summary>Colours of things. The names of the properties are those of the client.</summary>
public static class Dye
{
    /// <summary>The category of the raw colours. Clothes are dyed with them.</summary>
    public const string Pigment = "Pigment";

    /// <summary>The id of the paint for ship parts.</summary>
    public const string PaintCan = "shipPaint";

    /// <summary>The id of the paint for frames and decks.</summary>
    public const string PaintDrum = "shipPaintLarge";

    private const string PigmentProperty = "Pigment";

    /// <summary>What the client looks at first. A garment has up to three colours.</summary>
    private static readonly string[] ColourProperties = ["PrimaryColor", "SecondaryColor", "TertiaryColor"];

    /// <summary>The id of the pigment that gives something its colour, or null when nothing does.</summary>
    public static string? PigmentOf(ItemStack stack) => stack.Properties.GetValueOrDefault(PigmentProperty);

    /// <summary>Gives a material, or a pot of paint, the colour of something else.</summary>
    public static ItemStack Colour(ItemStack stack, ItemStack dye) => PigmentOf(dye) is { } pigment
        ? With(stack, (PigmentProperty, pigment), (ColourProperties[0], dye.Properties.GetValueOrDefault(ColourProperties[0])))
        : stack;

    /// <summary>Gives a garment the colours of the fabrics that it is made of.</summary>
    public static ItemStack ColourGarment(ItemStack garment, IReadOnlyList<ItemStack> fabrics) => With(garment,
    [
        .. fabrics.Zip(ColourProperties)
            .Where(part => PigmentOf(part.First) is not null)
            .Select(part => (part.Second, part.First.Properties.GetValueOrDefault(ColourProperties[0]))),
    ]);

    /// <summary>What is left of a material when the paint comes off.</summary>
    public static ItemStack Strip(ItemStack stack) => PigmentOf(stack) is null
        ? stack
        : stack with
        {
            Properties = stack.Properties
                .Where(property => property.Key != PigmentProperty && property.Key != ColourProperties[0])
                .ToDictionary(),
        };

    private static ItemStack With(ItemStack stack, params (string Name, string? Value)[] properties)
    {
        Dictionary<string, string> all = new(stack.Properties);
        foreach ((string name, string? value) in properties)
        {
            if (value is not null)
            {
                all[name] = value;
            }
        }

        return stack with { Properties = all };
    }
}
