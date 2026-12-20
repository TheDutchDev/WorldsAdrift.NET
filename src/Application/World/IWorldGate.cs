using WorldsAdrift.Domain.Characters;

namespace WorldsAdrift.Application.World;

/// <summary>Opens the way into the world for one player at a time.</summary>
public interface IWorldGate
{
    /// <param name="character">The character that enters.</param>
    /// <param name="streamCount">The number of parallel connections the client is going to make.</param>
    WorldEntrance Open(Character character, int streamCount);
}
