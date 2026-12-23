using System.Text.Json;
using WorldsAdrift.Domain.Crafting;

namespace WorldsAdrift.GameSchema.Crafting;

/// <summary>
/// How the client refers to schematics. It only has a list of the fixed ones, so the reference to a design or a hull is the whole schematic.
/// </summary>
internal static class ClientSchematics
{
    public static string ReferenceTo(Schematic? schematic) => schematic switch
    {
        null => string.Empty,
        { Design: null, Product: not ShipFrameProduct } => schematic.Id,
        _ => JsonSerializer.Serialize(SchematicDescription.Of(schematic), JsonSerializerOptions.Web),
    };

    /// <summary>Finds the id in a reference that the client sends back.</summary>
    public static string IdIn(string reference)
    {
        if (!reference.StartsWith('{'))
        {
            return reference;
        }

        try
        {
            using JsonDocument schematic = JsonDocument.Parse(reference);
            return schematic.RootElement.TryGetProperty("schematicId", out JsonElement id) ? id.ToString() : string.Empty;
        }
        catch (JsonException)
        {
            return string.Empty;
        }
    }

    /// <summary>The client knows by its id that a frame cannot be left out.</summary>
    public static string OnBlueprint(Schematic schematic) =>
        schematic.Id == FrameRecipe.IdOnBlueprints ? FrameRecipe.IdOnBlueprints : ReferenceTo(schematic);

    public static Improbable.Collections.List<string> ReferencesTo(IEnumerable<Schematic> schematics) =>
        [.. schematics.Select(ReferenceTo)];
}
