using Bossa.Travellers.Motion.Prediction;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Physics;

namespace WorldsAdrift.GameSchema.Ships;

/// <summary>
/// The points through which the client moves a ship. Each says where the ship is going to be a moment later, so that the client
/// already knows where to go when that moment comes.
/// </summary>
internal static class ControlPoints
{
    /// <summary>The client ignores points for a while when the server that sends them seems to change. There is only one.</summary>
    private const int Server = 2;

    private static readonly TimeSpan Ahead = TimeSpan.FromSeconds(0.75);

    /// <summary>The client counts milliseconds from here.</summary>
    private static readonly DateTimeOffset Epoch = new(2018, 3, 1, 0, 0, 0, TimeSpan.Zero);

    public static ShipControlPoint For(BodyMotion motion, DateTimeOffset moment)
    {
        WorldPosition position = motion.Position + (motion.Velocity * (float)Ahead.TotalSeconds);
        return new ShipControlPoint(
            (long)(moment + Ahead - Epoch).TotalMilliseconds,
            position.ToCoordinates(),
            motion.Rotation.ToPacked(),
            motion.Velocity.ToGame(),
            Server);
    }
}
