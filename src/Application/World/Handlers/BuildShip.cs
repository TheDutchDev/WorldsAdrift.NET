using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Shipbuilding;
using WorldsAdrift.Domain.Crafting;
using WorldsAdrift.Domain.Ships;
using WorldsAdrift.Domain.World.Ships;

namespace WorldsAdrift.Application.World.Handlers;

public sealed class BuildShip(Shipwright shipwright) : IEventHandler<ProductBuilt>
{
    /// <summary>A recipe for a frame asks for the beams first, and then for the decks.</summary>
    public void Handle(ProductBuilt @event)
    {
        if (@event is { Product: ShipFrameProduct { Design: { } design }, Place: ShipyardEntity shipyard, Materials: [{ } beams, { } decking] })
        {
            shipwright.Build(shipyard, new ShipFrame(design.Name, design.Hull, [beams]), decking);
        }
    }
}
