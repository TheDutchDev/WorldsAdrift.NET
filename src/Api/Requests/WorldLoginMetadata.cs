namespace WorldsAdrift.Api.Requests;

/// <summary>The part of the game's login metadata that tells who is entering the world.</summary>
public sealed record WorldLoginMetadata(string? BossaNetGameClientToken, string? CharacterUid);
