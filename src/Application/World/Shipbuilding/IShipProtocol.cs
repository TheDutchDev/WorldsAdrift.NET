using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Ships;

namespace WorldsAdrift.Application.World.Shipbuilding;

/// <summary>Translates between ships and the game's components.</summary>
public interface IShipProtocol
{
    /// <summary>The weight, the dock and what is on the ship.</summary>
    IReadOnlyList<ComponentPayload> Describe(ShipEntity ship);

    /// <summary>Where a part is and who holds it.</summary>
    IReadOnlyList<ComponentPayload> Describe(ShipPartEntity part);

    /// <summary>Which parts are attached to something.</summary>
    ComponentPayload DescribeLoad(IEnumerable<ShipPartEntity> parts);

    /// <summary>Whether the frame is being taken apart.</summary>
    ComponentPayload DescribeDissolving(ShipEntity ship);
}
