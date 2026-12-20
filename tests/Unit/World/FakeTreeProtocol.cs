using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Resources;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Resources;

namespace WorldsAdrift.Unit.World;

internal sealed class FakeTreeProtocol : ITreeProtocol
{
    public static readonly ComponentId CutOrder = new(1035);
    public static readonly ComponentId RegrowOrder = new(10351);

    /// <summary>What the next updates tell.</summary>
    public int? Sections { get; set; }

    public List<FelledPiece> Pieces { get; } = [];

    public ComponentPayload Cut(TreeEntity tree, PlayerEntity lumberjack) => new(CutOrder, []);

    public ComponentPayload Regrow() => new(RegrowOrder, []);

    public int? ReadSections(ComponentPayload update) => Sections;

    public IReadOnlyList<FelledPiece> ReadFelledPieces(ComponentPayload update) => [.. Pieces];
}
