using WorldsAdrift.Domain.World.Resources;

namespace WorldsAdrift.Application.World.Resources;

/// <summary>Tells what a player does with the salvage tool.</summary>
public interface ISalvagerProtocol
{
    IReadOnlyList<SalvagerShot> ReadShots(ComponentPayload update);

    /// <summary>The client only sends what changed, so the previous aim is needed too.</summary>
    TreeAim ReadAim(ComponentPayload update, TreeAim previous);
}
