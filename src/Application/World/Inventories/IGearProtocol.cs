using WorldsAdrift.Domain.Items;

namespace WorldsAdrift.Application.World.Inventories;

/// <summary>Translates what players do with a glider, a lamp and other gear that they wear.</summary>
public interface IGearProtocol
{
    /// <summary>Returns which gear was turned on or off.</summary>
    IReadOnlyDictionary<WearableSlot, bool> ReadUse(ComponentPayload update);
}
