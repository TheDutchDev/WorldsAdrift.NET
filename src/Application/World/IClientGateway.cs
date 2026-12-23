using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World;

/// <summary>Sends world operations to a connected client.</summary>
public interface IClientGateway
{
    void LoadPrefab(ClientId client, Prefab prefab);

    /// <summary>The client handles the whole snapshot in one frame. Its scripts rely on that.</summary>
    void AddEntity(ClientId client, EntitySnapshot snapshot);

    void RemoveEntity(ClientId client, EntityId entity);

    void UpdateComponent(ClientId client, EntityId entity, ComponentPayload update);

    /// <summary>Makes the client do something with an entity.</summary>
    void SendCommand(ClientId client, EntityId target, ComponentPayload command);

    /// <param name="client">The client that sent the command.</param>
    /// <param name="request">The number that the client gave it.</param>
    /// <param name="answer">What the client waits for.</param>
    void AnswerCommand(ClientId client, uint request, ComponentPayload answer);
}
