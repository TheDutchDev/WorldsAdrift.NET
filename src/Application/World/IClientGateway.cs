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
}
