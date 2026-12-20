using Bossa.Travellers.Materials;
using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Resources;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Resources;

namespace WorldsAdrift.GameSchema.Resources;

internal sealed class TreeProtocol : ITreeProtocol
{
    public ComponentPayload Describe(TreeEntity tree) =>
        Payload.Of(new TreeFSimState.Update().SetSectionMask(tree.Sections).SetSectionCount(tree.SectionCount));

    public IReadOnlyList<ComponentPayload> DescribeCut(TreeEntity tree, PlayerEntity lumberjack) =>
    [
        Payload.Of(new TreeState.Update().AddTreeSectionIsCut(new TreeSectionIsCut(
            tree.Id.ToGame(), lumberjack.Id.ToGame(), lumberjack.TreeAim.Section, lumberjack.TreeAim.IsUpperHalf))),
        Describe(tree),
    ];
}
