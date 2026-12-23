using WorldsAdrift.Application.World.Flying;
using WorldsAdrift.Application.World.Inventories;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.Ships;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Ships;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>Lets the core of a ship shake off everybody who hangs on its hull.</summary>
public sealed class PulseCore(
    InventoryKeeper keeper, WorldStage stage, IShipDeviceProtocol protocol, IWorldEventQueue queue, TimeProvider clock)
    : TriggerShipEffect(keeper, stage, queue, clock)
{
    protected override string Price => ItemType.AtlasShard;

    protected override bool IsTrigger(ShipPartEntity part, Purpose purpose) =>
        part.Type.Kind == ShipPartKind.Core && purpose == Purpose.Operate;

    protected override ShipEffect EffectOn(ShipEntity ship) => ship.Pulse;

    protected override IReadOnlyList<ComponentPayload> Describe(ShipEntity ship) => [protocol.DescribePulse(ship)];
}
