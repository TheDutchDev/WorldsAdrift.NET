using WorldsAdrift.Domain.World.Resources;

namespace WorldsAdrift.Application.World.Resources;

public interface ILodgingProtocol
{
    /// <summary>Tells whether something is still stuck. The physics program lets it fall when it is not.</summary>
    ComponentPayload Describe(ILodged piece);
}
