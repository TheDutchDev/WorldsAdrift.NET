using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Resources;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Resources;

namespace WorldsAdrift.Unit.World;

internal sealed class FakeMetalDepositProtocol : IMetalDepositProtocol
{
    public ComponentPayload Splinter(MetalDepositEntity deposit, WorldPosition point) => new(new ComponentId(12283), []);

    public IReadOnlyList<ComponentPayload> Describe(MetalDepositEntity deposit) => [new(new ComponentId(2103), [])];

    public ComponentPayload Release(DepositPieceEntity piece) => new(new ComponentId(2102), []);
}
