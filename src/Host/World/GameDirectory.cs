using System.Reflection;

namespace WorldsAdrift.Host.World;

/// <summary>Finds the player's own copy of the game: the one in the settings, or else the one this server was built with.</summary>
internal static class GameDirectory
{
    public static string Find(IConfiguration configuration) =>
        configuration["Game:Directory"]
        ?? typeof(GameDirectory).Assembly.GetCustomAttributes<AssemblyMetadataAttribute>()
            .Single(attribute => attribute.Key == nameof(GameDirectory)).Value!;
}
