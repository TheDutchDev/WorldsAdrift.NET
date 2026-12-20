using Bossa.Travellers.Interact;
using Improbable.Math;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.GameSchema.Templates;

internal sealed class HeldItemTemplates : IComponentTemplates
{
    public void AddTo(ComponentTemplateCatalog catalog) => catalog.Add((HeldItemEntity held) => new EquippableItemState.Data(
        equipped: true,
        player: held.Holder.Id.ToGame(),
        ownerId: held.Holder.Character.Uid.Value,
        active: true,
        lookingAt: NoEntity.Id,
        lookingAtInteractive: NoEntity.Id,
        lookHitPoint: new Coordinates(0, 0, 0),
        lookingDirectionEuler: new Vector3f(0, 0, 0),
        equipmentItemId: held.Item.Id,
        busy: false,
        slotId: held.HotBarSlot,
        playerId: held.Holder.Character.Uid.Value,
        playerName: held.Holder.Character.Name ?? string.Empty));
}
