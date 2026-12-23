using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Inventories;
using WorldsAdrift.Domain.Items;

namespace WorldsAdrift.Unit.World;

internal sealed class FakeGearProtocol : IGearProtocol
{
    /// <summary>What the next update tells.</summary>
    public Dictionary<WearableSlot, bool> Use { get; } = [];

    public IReadOnlyDictionary<WearableSlot, bool> ReadUse(ComponentPayload update) => Use;
}
