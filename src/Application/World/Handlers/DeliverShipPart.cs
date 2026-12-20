using System.Numerics;
using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Shipbuilding;
using WorldsAdrift.Domain.Crafting;
using WorldsAdrift.Domain.Ships;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>Puts a new ship part next to the place where it was built.</summary>
public sealed class DeliverShipPart(Shipwright shipwright) : IEventHandler<ProductBuilt>
{
    private static readonly Vector3 NextToStation = new(0, 2, 3.5f);

    public void Handle(ProductBuilt @event)
    {
        if (@event is { Product: ShipPartProduct product, Place: { } place })
        {
            shipwright.Deliver(
                new ShipPart(product.Part, @event.Design, @event.Materials),
                place.Position + Vector3.Transform(NextToStation, place.Rotation),
                place.Rotation);
        }
    }
}
