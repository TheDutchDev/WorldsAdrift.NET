namespace WorldsAdrift.Application.World;

/// <summary>The item and schematic descriptions the client requests after entering the world.</summary>
public interface IReferenceData
{
    ComponentPayload Answer { get; }
}
