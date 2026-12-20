using Improbable.Worker;
using WorldsAdrift.Application.World;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.GameSchema;

internal sealed class TypedComponentTemplate<TComponent, TEntity>(Func<TEntity, IComponentData<TComponent>?> create, bool belongsToClient)
    : ComponentTemplate(new ComponentId(GameComponents.IdOf<TComponent>()), belongsToClient)
    where TComponent : IComponentMetaclass
    where TEntity : WorldEntity
{
    public override object? Create(WorldEntity entity) => entity is TEntity match ? create(match) : null;

    public override void Apply(object update, object data) =>
        ((IComponentUpdate<TComponent>)update).ApplyTo((IComponentData<TComponent>)data);
}
