using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Resources;

namespace WorldsAdrift.Application.World.Resources;

public interface ITreeProtocol
{
    /// <summary>Tells which sections a tree has.</summary>
    ComponentPayload Describe(TreeEntity tree);

    /// <summary>The same, and who cut it where.</summary>
    IReadOnlyList<ComponentPayload> DescribeCut(TreeEntity tree, PlayerEntity lumberjack);
}
