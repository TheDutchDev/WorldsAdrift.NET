using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Resources;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Resources;

namespace WorldsAdrift.Unit.World;

internal sealed class FakeLodgingProtocol : ILodgingProtocol
{
    public static readonly ComponentId Loose = new(2102);
    public static readonly ComponentId Stuck = new(21020);

    public ComponentPayload Describe(ILodged piece) => new(piece.IsLodged ? Stuck : Loose, []);
}
