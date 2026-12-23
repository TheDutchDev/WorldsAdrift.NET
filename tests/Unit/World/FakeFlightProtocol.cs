using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Flying;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Physics;
using WorldsAdrift.Domain.World.Ships;
using WorldsAdrift.Domain.World.Ships.Flight;

namespace WorldsAdrift.Unit.World;

internal sealed class FakeFlightProtocol : IFlightProtocol
{
    public static readonly ComponentId Motion = new(1130);

    /// <summary>How the next update moves the levers.</summary>
    public Steering Request { get; set; } = Steering.Neutral;

    /// <summary>The ship that was last given to a pilot, or null when the pilot left.</summary>
    public ShipEntity? Piloted { get; private set; }

    public Steering ReadSteering(ComponentPayload update, Steering previous) => Request;

    public ComponentPayload DescribePiloting(HelmEntity? helm)
    {
        Piloted = helm?.Attachment?.Ship;
        return new ComponentPayload(new ComponentId(1109), []);
    }

    public IReadOnlyList<ComponentPayload> DescribeSteering(ShipEntity ship) => [new(new ComponentId(1113), [])];

    public ComponentPayload DescribeLevers(Steering steering) => new(new ComponentId(1111), []);

    public IReadOnlyList<ComponentPayload> DescribeMotion(ShipEntity ship, BodyMotion motion, DateTimeOffset moment) => [new(Motion, [])];

    /// <summary>What the last player was told to sit on.</summary>
    public SeatEntity? Seat { get; private set; }

    public ComponentPayload DescribeSitting(SeatEntity? seat)
    {
        Seat = seat;
        return new ComponentPayload(new ComponentId(1108), []);
    }

    public IReadOnlyList<ComponentPayload> DescribeHeat(EngineEntity engine) => [new ComponentPayload(new ComponentId(1300), [])];

    public IReadOnlyList<ComponentPayload> DescribeWork(ShipPartEntity part) => [];
}
