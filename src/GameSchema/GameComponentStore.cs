using WorldsAdrift.Application.World;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.GameSchema;

/// <summary>Keeps component values as the game's own objects. Only used from the thread that delivers network events.</summary>
internal sealed class GameComponentStore(ComponentTemplateCatalog templates) : IComponentStore
{
    private readonly Dictionary<EntityId, Dictionary<ComponentId, ComponentValue>> _values = [];

    public IReadOnlyList<ComponentPayload> Snapshot(WorldEntity entity) =>
    [
        .. ValuesOf(entity).Select(value =>
            new ComponentPayload(value.Key, ComponentCodec.SerializeSnapshot(value.Key.Value, value.Value.Data))),
    ];

    public IReadOnlyList<ComponentId> OwnedByClient(WorldEntity entity) =>
        [.. ValuesOf(entity).Where(value => value.Value.Template.BelongsToClient).Select(value => value.Key)];

    public bool Supports(WorldEntity entity, ComponentId component) => ValuesOf(entity).ContainsKey(component);

    public void Apply(WorldEntity entity, ComponentPayload update)
    {
        if (ValuesOf(entity).TryGetValue(update.Id, out ComponentValue? value))
        {
            value.Template.Apply(ComponentCodec.DeserializeUpdate(update.Id.Value, update.Data), value.Data);
        }
    }

    public TData ValueOf<TData>(WorldEntity entity, ComponentId component) => (TData)ValuesOf(entity)[component].Data;

    public void Forget(EntityId entity) => _values.Remove(entity);

    private Dictionary<ComponentId, ComponentValue> ValuesOf(WorldEntity entity)
    {
        if (!_values.TryGetValue(entity.Id, out Dictionary<ComponentId, ComponentValue>? values))
        {
            _values[entity.Id] = values = CreateValues(entity);
        }

        return values;
    }

    private Dictionary<ComponentId, ComponentValue> CreateValues(WorldEntity entity)
    {
        Dictionary<ComponentId, ComponentValue> values = [];
        foreach (ComponentTemplate template in templates.Templates)
        {
            if (template.Create(entity) is { } data)
            {
                values.Add(template.Component, new ComponentValue(template, data));
            }
        }

        return values;
    }
}
