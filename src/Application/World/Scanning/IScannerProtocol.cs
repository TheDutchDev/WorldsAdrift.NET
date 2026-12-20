using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Scanning;

public interface IScannerProtocol
{
    IReadOnlyList<Scan> ReadScans(ComponentPayload update);

    /// <summary>Describes the result of a scan, together with everything the player knows by now.</summary>
    IReadOnlyList<ComponentPayload> Describe(PlayerEntity player, ScanReport report);
}
