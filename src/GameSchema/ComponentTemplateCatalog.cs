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

    /// <summary>Adds a component that the server decides about. An entity for which the function returns null does not get it.</summary>
    public void Add<TComponent, TEntity>(Func<TEntity, IComponentData<TComponent>?> create)
        where TComponent : IComponentMetaclass
        where TEntity : WorldEntity =>
        _templates.Add(new TypedComponentTemplate<TComponent, TEntity>(create, belongsToClient: false));

    /// <summary>Adds a component that the controlling player's client decides about, under the same condition.</summary>
    public void AddForClient<TComponent, TEntity>(Func<TEntity, IComponentData<TComponent>?> create)
        where TComponent : IComponentMetaclass
        where TEntity : WorldEntity =>
        _templates.Add(new TypedComponentTemplate<TComponent, TEntity>(create, belongsToClient: true));
}
