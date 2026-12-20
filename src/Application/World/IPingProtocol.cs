namespace WorldsAdrift.Application.World;

public interface IPingProtocol
{
    /// <summary>Returns null when the update is not a ping.</summary>
    ComponentPayload? Answer(ComponentPayload update);
}
