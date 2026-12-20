using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Scanning;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Unit.World;

internal sealed class FakeScannerProtocol : IScannerProtocol
{
    /// <summary>What the next update scans.</summary>
    public Scan? Scan { get; set; }

    public List<ScanReport> Reports { get; } = [];

    public IReadOnlyList<Scan> ReadScans(ComponentPayload update) => Scan is { } scan ? [scan] : [];

    public IReadOnlyList<ComponentPayload> Describe(PlayerEntity player, ScanReport report)
    {
        Reports.Add(report);
        return [new ComponentPayload(new(1332), [])];
    }
}
