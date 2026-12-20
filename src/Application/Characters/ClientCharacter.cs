using System.Text.Json;
using System.Text.Json.Serialization;
using WorldsAdrift.Domain.Characters;

namespace WorldsAdrift.Application.Characters;

/// <summary>A character in the client's JSON format (CharacterCreationData). Used by both the lobby API and the player entity.</summary>
public sealed class ClientCharacter
{
    [JsonPropertyName("Id")]
    public int Index { get; init; }

    [JsonPropertyName("characterUid")]
    public string? Uid { get; init; }

    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    [JsonPropertyName("Server")]
    public string? Server { get; init; }

    [JsonPropertyName("serverIdentifier")]
    public string? ServerIdentifier { get; init; }

    /// <summary>The client treats a character without cosmetics as a reserved slot.</summary>
    [JsonPropertyName("Cosmetics")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public JsonElement? Cosmetics { get; init; }

    [JsonPropertyName("UniversalColors")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public JsonElement? UniversalColors { get; init; }

    [JsonPropertyName("isMale")]
    public bool IsMale { get; init; }

    [JsonPropertyName("seenIntro")]
    public bool SeenIntro { get; init; }

    [JsonPropertyName("skippedTutorial")]
    public bool SkippedTutorial { get; init; }

    public static ClientCharacter From(Character character, int index = 0) => new()
    {
        Index = index,
        Uid = character.Uid.Value,
        Name = character.Name,
        Server = character.Details?.ServerIdentifier,
        ServerIdentifier = character.Details?.ServerIdentifier,
        Cosmetics = ToElement(character.Details?.Appearance.Cosmetics),
        UniversalColors = ToElement(character.Details?.Appearance.Colors),
        IsMale = character.Details?.IsMale ?? false,
        SeenIntro = character.Details?.SeenIntro ?? false,
        SkippedTutorial = character.Details?.SkippedTutorial ?? false,
    };

    public CharacterDetails ToDetails() => new(
        Name ?? string.Empty,
        ServerIdentifier ?? string.Empty,
        new CharacterAppearance(ToText(Cosmetics), ToText(UniversalColors)),
        IsMale,
        SeenIntro,
        SkippedTutorial);

    private static JsonElement? ToElement(string? json) => json is null ? null : JsonElement.Parse(json);

    private static string ToText(JsonElement? element) => element?.GetRawText() ?? "{}";
}
