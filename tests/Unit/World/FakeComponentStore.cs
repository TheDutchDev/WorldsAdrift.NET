using WorldsAdrift.Application.World;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Unit.World;

internal sealed class FakeComponentStore : IComponentStore
{
    public static IReadOnlyList<ComponentId> ClientOwned { get; } =
    [
        PlayerComponents.ReferenceDataRequest,
        PlayerComponents.InventoryRequest,
        PlayerComponents.CraftingRequest,
        PlayerComponents.Interaction,
        PlayerComponents.Salvager,
        PlayerComponents.TreeAim,
        PlayerComponents.Placing,
        PlayerComponents.LogoutRequest,
    ];

    public List<uint> Applied { get; } = [];

    public List<EntityId> Forgotten { get; } = [];

    public IReadOnlyList<ComponentPayload> Snapshot(WorldEntity entity) => [new(new ComponentId(190602), [])];

    public IReadOnlyList<ComponentId> OwnedByClient(WorldEntity entity) => entity is PlayerEntity ? ClientOwned : [];

    public bool Supports(WorldEntity entity, ComponentId component) => true;

    public void Apply(WorldEntity entity, ComponentPayload update) => Applied.Add(update.Id.Value);

    public void Forget(EntityId entity) => Forgotten.Add(entity);
}
