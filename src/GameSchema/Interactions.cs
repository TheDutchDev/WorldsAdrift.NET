using Bossa.Travellers.Interact;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Placed;
using WorldsAdrift.Domain.World.Ships;
using WorldsAdrift.Domain.World.Ships.Guns;

namespace WorldsAdrift.GameSchema;

/// <summary>Describes what a player can do with something.</summary>
internal static class Interactions
{
    private const float ReachInMetres = 5;
    private const float SecondsToRegister = 3;

    /// <summary>The client measures to a point high above its foot.</summary>
    private const float ReachOfTower = 12;

    /// <summary>The last large update widened it, so that people can build a ship without walking back and forth.</summary>
    private const float ReachOfAssemblyStation = 30;

    public static InteractiveState.Data None => new(available: false, inUseBy: NoEntity.Id, interactions: [], syncSchematics: false);

    public static InteractiveState.Data Of(WorldEntity entity) => new(
        available: true,
        inUseBy: (entity as IOccupiable)?.User?.Id.ToGame() ?? NoEntity.Id,
        interactions: [.. PurposesOf(entity).Select(purpose => EntryFor(entity, purpose))],
        syncSchematics: false);

    private static Purpose[] PurposesOf(WorldEntity entity) => entity switch
    {
        GunEntity => [Purpose.Operate, Purpose.OpenContents],
        GeneratorEntity => [Purpose.Operate, Purpose.Boost],
        _ => [Purpose.Operate],
    };

    private static InteractionEntry EntryFor(WorldEntity entity, Purpose purpose) => new(
        InteractionProtocol.VerbFor(entity, purpose),
        ReachOf(entity),
        lockOnUse: false,
        activatedByItem: string.Empty,
        description: string.Empty,
        lockedDescription: string.Empty,
        exclusiveUse: entity is IOccupiable,
        timeToUse: entity is ReviverEntity ? SecondsToRegister : 0);

    private static float ReachOf(WorldEntity entity) => entity switch
    {
        TowerEntity => ReachOfTower,
        CraftingStationEntity => ReachOfAssemblyStation,
        _ => ReachInMetres,
    };
}
