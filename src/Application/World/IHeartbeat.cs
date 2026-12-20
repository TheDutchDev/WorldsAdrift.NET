namespace WorldsAdrift.Application.World;

/// <summary>The sign of life the client expects from the server. Without one for 65 seconds it disconnects itself.</summary>
public interface IHeartbeat
{
    ComponentPayload Next();
}
