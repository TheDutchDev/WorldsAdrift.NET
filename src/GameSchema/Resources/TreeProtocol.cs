using Bossa.Travellers.Materials;
using Improbable.Collections;
using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Resources;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Resources;

namespace WorldsAdrift.GameSchema.Resources;

internal sealed class TreeProtocol : ITreeProtocol
{
    public ComponentPayload Cut(TreeEntity tree, PlayerEntity lumberjack) => Payload.Of(new TreeState.Update().AddTreeSectionIsCut(
        new TreeSectionIsCut(tree.Id.ToGame(), lumberjack.Id.ToGame(), lumberjack.TreeAim.Section, lumberjack.TreeAim.IsUpperHalf)));

    public ComponentPayload Regrow() => Payload.Of(new TreeState.Update().AddRespawn(new Respawn()));

    public int? ReadSections(ComponentPayload update)
    {
        Option<int> sections = Read(update).sectionMask;
        return sections.HasValue ? sections.Value : null;
    }

    public IReadOnlyList<FelledPiece> ReadFelledPieces(ComponentPayload update) =>
        [.. Read(update).spawnNewTreeBit.Select(bit => new FelledPiece(bit.sectionMask, bit.position.ToPosition(), bit.rotation.ToRotation()))];

    private static TreeFSimState.Update Read(ComponentPayload update) =>
        (TreeFSimState.Update)ComponentCodec.DeserializeUpdate(update.Id.Value, update.Data);
}
