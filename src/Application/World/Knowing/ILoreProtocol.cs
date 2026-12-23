using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.World.Lore;

namespace WorldsAdrift.Application.World.Knowing;

/// <summary>Translates between collected writings and the game's components.</summary>
public interface ILoreProtocol
{
    /// <summary>Returns the pieces of which the client wants to know the text.</summary>
    IReadOnlyList<LoreId> ReadQuestions(ComponentPayload update);

    ComponentPayload Describe(IReadOnlyCollection<LorePiece> pieces);

    /// <param name="knowledge">Everything the player knows.</param>
    /// <param name="piece">What was just added. The client does not ask for its text, so it has to come along.</param>
    ComponentPayload DescribeCollected(Knowledge knowledge, LorePiece piece);
}
