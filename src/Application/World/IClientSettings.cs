namespace WorldsAdrift.Application.World;

/// <summary>Settings of the game that the server decides. Clients ask for them now and then while they are connected.</summary>
public interface IClientSettings
{
    IReadOnlyDictionary<string, string> Values { get; }
}
