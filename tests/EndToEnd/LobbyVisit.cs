using WorldsAdrift.TestClient;

namespace WorldsAdrift.EndToEnd;

/// <summary>What the game takes along from the lobby to the world.</summary>
public sealed record LobbyVisit(ClientCharacterData Character, string Token, SocialClient Social);
