using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World;

/// <summary>Holds the current component values of every entity.</summary>
public interface IComponentStore
{
    IReadOnlyList<ComponentPayload> Snapshot(WorldEntity entity);

    IReadOnlyList<ComponentId> OwnedBy(ComponentOwner owner, WorldEntity entity);

    bool Supports(WorldEntity entity, ComponentId component);

    void Apply(WorldEntity entity, ComponentPayload update);

    void Forget(EntityId entity);
}
