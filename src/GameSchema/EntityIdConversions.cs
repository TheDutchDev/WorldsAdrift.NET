using WorldsAdrift.Domain.World;

namespace WorldsAdrift.GameSchema;

internal static class EntityIdConversions
{
    public static Improbable.EntityId ToGame(this EntityId id) => new(id.Value);

    public static EntityId ToDomain(this Improbable.EntityId id) => new(id.Id);
}
