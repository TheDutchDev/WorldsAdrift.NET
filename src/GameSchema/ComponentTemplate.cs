using WorldsAdrift.Application.World;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.GameSchema;

/// <summary>Creates a component's starting value for one kind of entity and applies later updates to it.</summary>
internal abstract class ComponentTemplate(ComponentId component, bool belongsToClient)
{
    public ComponentId Component { get; } = component;

    /// <summary>Whether the client of the controlling player decides about it, instead of the server.</summary>
    public bool BelongsToClient { get; } = belongsToClient;

    /// <summary>Returns null when this template is not meant for this kind of entity.</summary>
    public abstract object? Create(WorldEntity entity);

    public abstract void Apply(object update, object data);
}
