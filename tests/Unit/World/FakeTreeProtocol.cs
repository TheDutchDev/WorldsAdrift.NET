using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Resources;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Resources;

namespace WorldsAdrift.Unit.World;

internal sealed class FakeTreeProtocol : ITreeProtocol
{
    public static readonly ComponentId Sections = new(1036);

    public ComponentPayload Describe(TreeEntity tree) => new(Sections, []);

    public IReadOnlyList<ComponentPayload> DescribeCut(TreeEntity tree, PlayerEntity lumberjack) => [Describe(tree)];
}
