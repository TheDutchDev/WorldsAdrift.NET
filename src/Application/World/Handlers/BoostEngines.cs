using WorldsAdrift.Application.World.Flying;
using WorldsAdrift.Application.World.Inventories;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Ships;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>Pours moonshine in the fuel, which makes the engines stronger for a short while.</summary>
public sealed class BoostEngines(
    InventoryKeeper keeper, WorldStage stage, IFlightProtocol protocol, IWorldEventQueue queue, TimeProvider clock)
    : TriggerShipEffect(keeper, stage, queue, clock)
{
    protected override string Price => ItemType.Moonshine;

    protected override bool IsTrigger(ShipPartEntity part, Purpose purpose) => part is GeneratorEntity && purpose == Purpose.Boost;

    protected override ShipEffect EffectOn(ShipEntity ship) => ship.Boost;

    protected override IReadOnlyList<ComponentPayload> Describe(ShipEntity ship) => protocol.DescribeSteering(ship);
}
