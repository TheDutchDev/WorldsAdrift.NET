using Bossa.Travellers.Interact;
using WorldsAdrift.Application.World;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Placed;
using WorldsAdrift.Domain.World.Ships;

namespace WorldsAdrift.GameSchema;

internal sealed class InteractionProtocol : IInteractionProtocol
{
    public static InteractVerb VerbFor(WorldEntity entity) => entity switch
    {
        IContainer => InteractVerb.Inventory,
        StationEntity => InteractVerb.Craft,
        HelmEntity => InteractVerb.Man,
        ShipPartEntity => InteractVerb.Activate,
        _ => InteractVerb.PickUp,
    };

    public IReadOnlyList<EntityId> ReadUsed(ComponentPayload update) =>
    [
        .. Read(update).interactWithObject
            .Where(use => use.verb != InteractVerb.ReclaimShip && use.target.IsValid())
            .Select(use => use.target.ToDomain()),
    ];

    public IReadOnlyList<EntityId> ReadReclaimed(ComponentPayload update) =>
        [.. Read(update).interactWithObject.Where(use => use.verb == InteractVerb.ReclaimShip).Select(use => use.target.ToDomain())];

    /// <summary>Pressing the use key while looking at nothing ends what the player was doing.</summary>
    public bool ReadReleased(ComponentPayload update) =>
        Read(update) is var request && (request.releaseInteraction.Count > 0 || request.interactWithObject.Any(use => !use.target.IsValid()));

    public ComponentPayload Occupied(WorldEntity entity, PlayerEntity player) => Payload.Of(new InteractiveState.Update()
        .SetInUseBy(player.Id.ToGame())
        .AddInteract(new Interact(VerbFor(entity), player.Id.ToGame(), player.Character.Uid.Value)));

    public ComponentPayload Vacated() => Payload.Of(new InteractiveState.Update().SetInUseBy(NoEntity.Id));

    public ComponentPayload DescribeUse(PlayerEntity player) => Payload.Of(new InteractAgentServerState.Update()
        .SetExclusivelyUsingEntityId(player.Using?.Id.ToGame() ?? NoEntity.Id));

    private static InteractAgentState.Update Read(ComponentPayload update) =>
        (InteractAgentState.Update)ComponentCodec.DeserializeUpdate(update.Id.Value, update.Data);
}
