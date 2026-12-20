using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Scanning;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>Tells what something is, when that is the same for everyone.</summary>
public sealed class ScanEntity(WorldStage stage, IScannerProtocol protocol) : IEventHandler<EntityScanned>
{
    public void Handle(EntityScanned @event)
    {
        if (@event.Target is IScannable scannable and not DatabankEntity)
        {
            PlayerEntity player = @event.Session.Player;
            stage.Update(player, protocol.Describe(player, new ScanReport(scannable.Describe())));
        }
    }
}
