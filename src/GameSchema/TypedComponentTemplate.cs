using Improbable.Worker;
using WorldsAdrift.Application.World;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.GameSchema;

internal sealed class TypedComponentTemplate<TComponent, TEntity>(
    Func<TEntity, IComponentData<TComponent>> create, Func<TEntity, ComponentOwner> ownerFor)
    : ComponentTemplate(new ComponentId(GameComponents.IdOf<TComponent>()))
    where TComponent : IComponentMetaclass
    where TEntity : WorldEntity
{
    public override ComponentOwner OwnerFor(WorldEntity entity) => ownerFor((TEntity)entity);

    public override object? Create(WorldEntity entity) => entity is TEntity match ? create(match) : null;

    public override void Apply(object update, object data) =>
        ((IComponentUpdate<TComponent>)update).ApplyTo((IComponentData<TComponent>)data);
}
