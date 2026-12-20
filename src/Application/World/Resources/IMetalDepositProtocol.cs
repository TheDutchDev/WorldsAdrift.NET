using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Resources;

namespace WorldsAdrift.Application.World.Resources;

public interface IMetalDepositProtocol
{
    /// <summary>Shows a hit to the players who did not shoot.</summary>
    ComponentPayload Splinter(MetalDepositEntity deposit, WorldPosition point);

    IReadOnlyList<ComponentPayload> Describe(MetalDepositEntity deposit);

    ComponentPayload Release(DepositPieceEntity piece);
}
