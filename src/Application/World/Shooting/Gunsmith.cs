using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Inventories;
using WorldsAdrift.Domain.World.Ships.Guns;

namespace WorldsAdrift.Application.World.Shooting;

/// <summary>Fires guns and shows what that does to them.</summary>
public sealed class Gunsmith(WorldStage stage, IGunProtocol protocol, IInventoryProtocol inventories, IEventBus events)
{
    /// <summary>Returns false when the gun cannot fire.</summary>
    public bool TryFire(GunEntity gun, DateTimeOffset moment)
    {
        if (!gun.TryFire(moment))
        {
            return false;
        }

        stage.Update(gun, inventories.DescribeContents(gun.Contents));
        stage.Update(gun, protocol.DescribeHeat(gun));
        events.Publish(new ContentsChanged(gun));
        return true;
    }
}
