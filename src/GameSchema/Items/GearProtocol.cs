using Bossa.Travellers.Utilityslot;
using Improbable.Collections;
using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Inventories;
using WorldsAdrift.Domain.Items;

namespace WorldsAdrift.GameSchema.Items;

internal sealed class GearProtocol : IGearProtocol
{
    public IReadOnlyDictionary<WearableSlot, bool> ReadUse(ComponentPayload update)
    {
        var use = (UtilitySlotActivatedState.Update)ComponentCodec.DeserializeUpdate(update.Id.Value, update.Data);
        (WearableSlot Slot, Option<bool> IsActive)[] all =
            [(WearableSlot.UtilityHead, use.head), (WearableSlot.Utility, use.body), (WearableSlot.UtilityFeet, use.feet)];
        return all.Where(gear => gear.IsActive.HasValue).ToDictionary(gear => gear.Slot, gear => gear.IsActive.Value);
    }
}
