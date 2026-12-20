using System.Numerics;
using WorldsAdrift.Domain.Ships;

namespace WorldsAdrift.Domain.World.Ships;

public sealed class HornEntity(EntityId id, ShipPart part, WorldPosition position, Quaternion rotation)
    : ShipPartEntity(id, part, position, rotation)
{
    private static readonly TimeSpan TimeToFill = TimeSpan.FromSeconds(30);

    private DateTimeOffset _ready;

    /// <summary>Returns whether there was enough air in it.</summary>
    public bool Sound(DateTimeOffset now)
    {
        bool isReady = now >= _ready;
        _ready = isReady ? now + TimeToFill : _ready;
        return isReady;
    }
}
