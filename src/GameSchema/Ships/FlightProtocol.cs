using Bossa.Travellers.Controls;
using Bossa.Travellers.Motion.Prediction;
using Bossa.Travellers.Ship;
using Improbable.Corelib.Math;
using Improbable.Math;
using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Flying;
using WorldsAdrift.Domain.World.Physics;
using WorldsAdrift.Domain.World.Ships;
using WorldsAdrift.Domain.World.Ships.Flight;

namespace WorldsAdrift.GameSchema.Ships;

internal sealed class FlightProtocol : IFlightProtocol
{
    /// <summary>The client shows the engines at their best when this is 1.</summary>
    private const float Unchanged = 1;

    public static ShipControlInput.Data LeversOf(Steering steering) => new(steering.Axes.ToGame(), steering.Vertical, steering.Throttle);

    public static ShipControlState.Data ControlsOf(ShipEntity ship) => new(
        horizontalForce: ship.Steering.Throttle,
        fuelConsumption: 0,
        ship.Steering.Axes.ToGame(),
        ship.Steering.Vertical,
        isBoosting: false,
        boostCooldownTime: 0);

    public static FuelTankState.Data TankOf(ShipEntity ship) => new(ship.FuelCapacity, ship.Fuel, subtanks: 0);

    public static FuelGaugeState.Data GaugeOf(ShipPartEntity instrument) => instrument.Attachment is { Ship: { } ship }
        ? new FuelGaugeState.Data(ship.FuelCapacity, ship.Fuel)
        : new FuelGaugeState.Data(capacity: 0, fuel: 0);

    public static ShipEngineState.Data StateOf(EngineEntity engine, float overheatTemperature)
    {
        Steering steering = SteeringOf(engine);
        return new ShipEngineState.Data(
            engine.Power,
            steering.Throttle,
            ForwardOf(engine),
            engine.Consumption,
            currentPercentSpin: engine.Spin,
            spinup: Unchanged,
            overheatTemperature,
            shipThrottle: steering.Throttle,
            shipVertical: steering.Vertical,
            heatEfficiency: Unchanged,
            boost: 0);
    }

    public static WingState.Data StateOf(WingEntity wing)
    {
        Steering steering = SteeringOf(wing);
        return new WingState.Data(
            wing.Power,
            pivotSpeed: Unchanged,
            axes: steering.Axes.ToGame(),
            targetAxes: steering.Axes.ToGame(),
            wing.AirBrake,
            ForwardOf(wing),
            steering.Throttle);
    }

    public Steering ReadSteering(ComponentPayload update, Steering previous)
    {
        ShipControlInput.Update input = (ShipControlInput.Update)ComponentCodec.DeserializeUpdate(update.Id.Value, update.Data);
        return new Steering(
            input.shipAxes.HasValue ? Within(input.shipAxes.Value) : previous.Axes,
            input.vertical.HasValue ? Within(input.vertical.Value) : previous.Vertical,
            input.throttle.HasValue ? Within(input.throttle.Value) : previous.Throttle);
    }

    public ComponentPayload DescribePiloting(HelmEntity? helm)
    {
        PilotState.Update update = new PilotState.Update()
            .SetDrivingEntityId(helm?.Attachment?.Ship.Id.ToGame() ?? NoEntity.Id)
            .SetControlEntityId(helm?.Id.ToGame() ?? NoEntity.Id)
            .SetControlType(helm is null ? ControlVehicleType.None : ControlVehicleType.Ship);
        return Payload.Of(helm is null ? update.AddStopPiloting(default) : update.AddStartPiloting(default));
    }

    public IReadOnlyList<ComponentPayload> DescribeSteering(ShipEntity ship) =>
        [DescribeLevers(ship.Steering), Payload.Of(ControlsOf(ship).ToUpdate())];

    public ComponentPayload DescribeLevers(Steering steering) => Payload.Of(LeversOf(steering).ToUpdate());

    public IReadOnlyList<ComponentPayload> DescribeMotion(ShipEntity ship, BodyMotion motion, DateTimeOffset moment) =>
    [
        Payload.Of(new SSPPredictedMotionState.Update().SetLatestControlPoint(ControlPoints.For(motion, moment))),
        Payload.Of(Transforms.ChangeOf(ship, isAtRest: ship.Dock is not null)),
        Payload.Of(TankOf(ship).ToUpdate()),
    ];

    public IReadOnlyList<ComponentPayload> DescribeWork(ShipPartEntity part) => part switch
    {
        EngineEntity engine =>
        [
            Payload.Of(new ShipEngineState.Update()
                .SetThrottle(SteeringOf(engine).Throttle)
                .SetCurrentPercentSpin(engine.Spin)
                .SetShipThrottle(SteeringOf(engine).Throttle)
                .SetShipVertical(SteeringOf(engine).Vertical)),
        ],
        WingEntity wing => [Payload.Of(StateOf(wing).ToUpdate())],
        { Type.Kind: Domain.Ships.ShipPartKind.Instrument } => [Payload.Of(GaugeOf(part).ToUpdate())],
        _ => [],
    };

    private static Steering SteeringOf(ShipPartEntity part) => part.Attachment?.Ship.Steering ?? Steering.Neutral;

    /// <summary>Where the part points, seen from the ship.</summary>
    private static Vector3d ForwardOf(ShipPartEntity part)
    {
        System.Numerics.Vector3 forward = part.Attachment is null
            ? System.Numerics.Vector3.UnitZ
            : System.Numerics.Vector3.Transform(System.Numerics.Vector3.UnitZ, part.PlaceOnShip.Rotation);
        return new Vector3d(forward.X, forward.Y, forward.Z);
    }

    private static System.Numerics.Vector3 Within(Vector3f axes) => new(Within(axes.X), Within(axes.Y), Within(axes.Z));

    private static float Within(float lever) => float.IsFinite(lever) ? Math.Clamp(lever, -1, 1) : 0;
}
