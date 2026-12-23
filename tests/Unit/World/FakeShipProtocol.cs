using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Shipbuilding;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Ships;

namespace WorldsAdrift.Unit.World;

internal sealed class FakeShipProtocol : IShipProtocol
{
    public IReadOnlyList<ComponentPayload> Describe(ShipEntity ship) => [new(new ComponentId(1257), [])];

    public IReadOnlyList<ComponentPayload> Describe(ShipPartEntity part) => [new(new ComponentId(1120), [])];

    public ComponentPayload DescribeLoad(IEnumerable<ShipPartEntity> parts) => new(new ComponentId(190601), []);

    public ComponentPayload DescribeDissolving(ShipEntity ship) => new(new ComponentId(ship.IsDissolving ? 1u : 0u), []);
}
