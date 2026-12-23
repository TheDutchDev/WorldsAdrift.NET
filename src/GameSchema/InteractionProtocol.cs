using Bossa.Travellers.Interact;
using WorldsAdrift.Application.World;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Placed;
using WorldsAdrift.Domain.World.Ships;
using WorldsAdrift.Domain.World.Ships.Guns;

namespace WorldsAdrift.GameSchema;

internal sealed class InteractionProtocol : IInteractionProtocol
{
    public static InteractVerb VerbFor(WorldEntity entity, Purpose purpose = Purpose.Operate) => entity switch
    {
        GunEntity when purpose == Purpose.Operate => InteractVerb.Man,
        IContainer => InteractVerb.Inventory,
        IStation => InteractVerb.Craft,
        GeneratorEntity when purpose == Purpose.Boost => InteractVerb.ShipBoost,
        HelmEntity or SeatEntity => InteractVerb.Man,
        ShipPartEntity or TowerEntity => InteractVerb.Activate,
        _ => InteractVerb.PickUp,
    };

    public IReadOnlyList<EntityUse> ReadUsed(ComponentPayload update) =>
    [
        .. Read(update).interactWithObject
            .Where(use => use.verb != InteractVerb.ReclaimShip && use.target.IsValid())
            .Select(use => new EntityUse(use.target.ToDomain(), PurposeOf(use.verb))),
    ];

    public IReadOnlyList<EntityId> ReadReclaimed(ComponentPayload update) =>
        [.. Read(update).interactWithObject.Where(use => use.verb == InteractVerb.ReclaimShip).Select(use => use.target.ToDomain())];

    /// <summary>Pressing the use key while looking at nothing ends what the player was doing.</summary>
    public bool ReadReleased(ComponentPayload update) =>
        Read(update) is var request && (request.releaseInteraction.Count > 0 || request.interactWithObject.Any(use => !use.target.IsValid()));

    public ComponentPayload Occupied(WorldEntity entity, PlayerEntity player, Purpose purpose) => Payload.Of(new InteractiveState.Update()
        .SetInUseBy(player.Id.ToGame())
        .AddInteract(new Interact(VerbFor(entity, purpose), player.Id.ToGame(), player.Character.Uid.Value)));

    public ComponentPayload Vacated() => Payload.Of(new InteractiveState.Update().SetInUseBy(NoEntity.Id));

    public ComponentPayload Withdrawn() =>
        Payload.Of(new InteractiveState.Update().SetAvailable(false).SetInUseBy(NoEntity.Id));

    public ComponentPayload DescribeUse(PlayerEntity player) => Payload.Of(new InteractAgentServerState.Update()
        .SetExclusivelyUsingEntityId(player.Using?.Id.ToGame() ?? NoEntity.Id));

    private static Purpose PurposeOf(InteractVerb verb) => verb switch
    {
        InteractVerb.Inventory => Purpose.OpenContents,
        InteractVerb.ShipBoost => Purpose.Boost,
        _ => Purpose.Operate,
    };

    private static InteractAgentState.Update Read(ComponentPayload update) =>
        (InteractAgentState.Update)ComponentCodec.DeserializeUpdate(update.Id.Value, update.Data);
}
