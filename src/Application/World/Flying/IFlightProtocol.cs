using WorldsAdrift.Domain.World.Physics;
using WorldsAdrift.Domain.World.Ships;
using WorldsAdrift.Domain.World.Ships.Flight;

namespace WorldsAdrift.Application.World.Flying;

/// <summary>Translates between flying ships and the game's components.</summary>
public interface IFlightProtocol
{
    /// <summary>What the pilot's client asks for. It only mentions what changed.</summary>
    Steering ReadSteering(ComponentPayload update, Steering previous);

    /// <summary>Tells a player which ship they steer, or that they no longer do.</summary>
    ComponentPayload DescribePiloting(HelmEntity? helm);

    /// <summary>Tells a player what they sit on, or that they no longer do.</summary>
    ComponentPayload DescribeSitting(SeatEntity? seat);

    /// <summary>How the levers of the ship stand.</summary>
    IReadOnlyList<ComponentPayload> DescribeSteering(ShipEntity ship);

    /// <summary>How the levers on the helm stand.</summary>
    ComponentPayload DescribeLevers(Steering steering);

    /// <summary>Where the ship is and where it is going.</summary>
    IReadOnlyList<ComponentPayload> DescribeMotion(ShipEntity ship, BodyMotion motion, DateTimeOffset moment);

    /// <summary>How hot an engine is.</summary>
    IReadOnlyList<ComponentPayload> DescribeHeat(EngineEntity engine);

    /// <summary>What a part that takes part in the flight is doing. Empty for other parts.</summary>
    IReadOnlyList<ComponentPayload> DescribeWork(ShipPartEntity part);
}
