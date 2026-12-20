using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Resources;

namespace WorldsAdrift.Application.World.Resources;

/// <summary>Talks with the physics program about cutting trees.</summary>
public interface ITreeProtocol
{
    ComponentPayload Cut(TreeEntity tree, PlayerEntity lumberjack);

    ComponentPayload Regrow();

    /// <summary>Returns the sections that are left, or null when that did not change.</summary>
    int? ReadSections(ComponentPayload update);

    IReadOnlyList<FelledPiece> ReadFelledPieces(ComponentPayload update);
}
