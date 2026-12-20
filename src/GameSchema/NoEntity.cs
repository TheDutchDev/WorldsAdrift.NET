using Improbable;

namespace WorldsAdrift.GameSchema;

internal static class NoEntity
{
    /// <summary>The same value as the SDK's EntityId.InvalidEntityId, which is marked obsolete but is what the client compares with.</summary>
    public static EntityId Id { get; } = new(-1);
}
