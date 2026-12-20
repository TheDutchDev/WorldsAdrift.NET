using Improbable.Worker;
using WorldsAdrift.Application.World;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.GameSchema;

internal sealed class ComponentTemplateCatalog
{
    private readonly List<ComponentTemplate> _templates = [];

    public ComponentTemplateCatalog(IEnumerable<IComponentTemplates> sources)
    {
        foreach (IComponentTemplates source in sources)
        {
            source.AddTo(this);
        }
    }

    public IReadOnlyList<ComponentTemplate> Templates => _templates;

    /// <summary>Adds a component that the server decides about.</summary>
    public void Add<TComponent, TEntity>(Func<TEntity, IComponentData<TComponent>> create)
        where TComponent : IComponentMetaclass
        where TEntity : WorldEntity =>
        Add(create, _ => ComponentOwner.Server);

    /// <summary>Adds a component that the controlling player's client decides about.</summary>
    public void AddForClient<TComponent, TEntity>(Func<TEntity, IComponentData<TComponent>> create)
        where TComponent : IComponentMetaclass
        where TEntity : WorldEntity =>
        Add(create, _ => ComponentOwner.Client);

    /// <summary>Adds a component that the physics program decides about.</summary>
    public void AddForPhysics<TComponent, TEntity>(Func<TEntity, IComponentData<TComponent>> create)
        where TComponent : IComponentMetaclass
        where TEntity : WorldEntity =>
        Add(create, _ => ComponentOwner.Physics);

    /// <summary>Adds a component whose owner differs between entities.</summary>
    public void Add<TComponent, TEntity>(Func<TEntity, IComponentData<TComponent>> create, Func<TEntity, ComponentOwner> ownerFor)
        where TComponent : IComponentMetaclass
        where TEntity : WorldEntity =>
        _templates.Add(new TypedComponentTemplate<TComponent, TEntity>(create, ownerFor));
}
