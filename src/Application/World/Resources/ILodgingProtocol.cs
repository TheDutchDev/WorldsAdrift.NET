using WorldsAdrift.Domain.World.Resources;

namespace WorldsAdrift.Application.World.Resources;

public interface ILodgingProtocol
{
    /// <summary>Tells whether something is still stuck.</summary>
    ComponentPayload Describe(ILodged piece);
}
