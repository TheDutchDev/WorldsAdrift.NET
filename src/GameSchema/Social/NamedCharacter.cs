using System.Text.Json.Serialization;

namespace WorldsAdrift.GameSchema.Social;

/// <summary>A character in the JSON of social messages.</summary>
internal sealed record NamedCharacter([property: JsonPropertyName("uid")] string Uid, [property: JsonPropertyName("name")] string Name);
