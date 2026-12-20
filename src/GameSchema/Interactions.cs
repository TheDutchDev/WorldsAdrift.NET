using Bossa.Travellers.Interact;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.GameSchema;

/// <summary>Describes what a player can do with something.</summary>
internal static class Interactions
{
    private const float ReachInMetres = 5;

    public static InteractiveState.Data None => new(available: false, inUseBy: NoEntity.Id, interactions: [], syncSchematics: false);

    public static InteractiveState.Data Of(WorldEntity entity) => new(
        available: true,
        inUseBy: (entity as IOccupiable)?.User?.Id.ToGame() ?? NoEntity.Id,
        interactions:
        [
            new InteractionEntry(
                InteractionProtocol.VerbFor(entity),
                ReachInMetres,
                lockOnUse: false,
                activatedByItem: string.Empty,
                description: string.Empty,
                lockedDescription: string.Empty,
                exclusiveUse: entity is IOccupiable,
                timeToUse: 0),
        ],
        syncSchematics: false);
}
