namespace WorldsAdrift.TestClient;

/// <summary>Mirrors the client's CharacterCustomisationVisualizer.ItemData.</summary>
public sealed class ClientItemData
{
    public string? Id;
    public string? Prefab;
    public Dictionary<string, ClientColor> ColorProps = [];
    public float Health;
}
