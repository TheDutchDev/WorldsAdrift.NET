namespace WorldsAdrift.TestClient;

/// <summary>Mirrors the client's CharacterCreationData, field for field.</summary>
public sealed class ClientCharacterData
{
    public int Id;
    public string? characterUid;
    public string? Name;
    public string? Server;
    public string? serverIdentifier;
    public Dictionary<ClientSlotType, ClientItemData>? Cosmetics;
    public ClientUniversalColors UniversalColors;
    public bool isMale;
    public bool seenIntro;
    public bool skippedTutorial;
}
