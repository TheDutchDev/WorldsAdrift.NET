namespace WorldsAdrift.Domain.World;

/// <summary>Something the scanner can tell about, whoever scans it.</summary>
public interface IScannable
{
    ScanText Describe();
}
