using Bossa.Travellers.Interact;
using Bossa.Travellers.Inventory;
using Bossa.Travellers.Items;
using Bossa.Travellers.Player;
using Bossa.Travellers.Ship.Lock;
using Bossa.Travellers.World;
using Improbable.Collections;
using Improbable.Math;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.GameSchema.Templates;

internal sealed class InteractionTemplates : IComponentTemplates
{
    public void AddTo(ComponentTemplateCatalog catalog)
    {
        catalog.AddForClient((PlayerEntity _) => new InteractAgentState.Data(
            useItemKeyHeld: false,
            lookingAt: NoEntity.Id,
            lookingAtInteractive: NoEntity.Id,
            debugLookingAt: NoEntity.Id,
            lookDirectionEuler: new Vector3f(0, 0, 0),
            lookHitPoint: new Coordinates(0, 0, 0),
            itemSlot: -1,
            selectedHotbar: 0));
        catalog.Add((PlayerEntity _) => new InteractAgentServerState.Data(
            equipId: NoEntity.Id,
            equipInventoryId: -1,
            aimType: 1,
            forcedInteract: NoEntity.Id,
            exclusivelyUsingEntityId: NoEntity.Id,
            MultitoolMode.Default,
            selectedHotbarItem: new Option<ScalaSlottedInventoryItem>()));
        catalog.Add((PlayerEntity _) => new ShipyardVisitorState.Data(NoEntity.Id, code: string.Empty));
        catalog.Add((PlayerEntity player) => new LorePiecesCollectorGsimState.Data(LoreProtocol.IdsOf(player.Knowledge)));
        catalog.AddForClient((PlayerEntity _) => new LorePiecesCollectorClientState.Data());
        catalog.Add((PlayerEntity _) => new FeedbackListener.Data());
    }
}
