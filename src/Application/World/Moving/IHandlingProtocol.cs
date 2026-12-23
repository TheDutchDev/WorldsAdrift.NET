using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Physics;

namespace WorldsAdrift.Application.World.Moving;

/// <summary>Translates how players pull and push loose things from the game's components.</summary>
public interface IHandlingProtocol
{
    /// <summary>What the player's grappling hook pulls at the moment, or null when it is not stuck in anything that could move.</summary>
    RopePull? RopeOf(PlayerEntity player);

    IReadOnlyList<Shove> ReadShoves(ComponentPayload update);
}
