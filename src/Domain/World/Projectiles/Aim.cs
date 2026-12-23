using System.Numerics;

namespace WorldsAdrift.Domain.World.Projectiles;

/// <summary>Where a gun points, seen from the gun.</summary>
/// <param name="Yaw">To the right, in degrees.</param>
/// <param name="Pitch">Down, in degrees.</param>
public readonly record struct Aim(float Yaw, float Pitch)
{
    private const float LowestPitch = -45;
    private const float HighestPitch = 30;

    public Vector3 Direction
    {
        get
        {
            (float right, float ahead) = MathF.SinCos(float.DegreesToRadians(Yaw));
            (float down, float level) = MathF.SinCos(float.DegreesToRadians(Pitch));
            return new Vector3(right * level, -down, ahead * level);
        }
    }

    /// <param name="share">Which part of the way to turn. 1 and more is all of it.</param>
    public Aim TurnTo(Aim other, float share)
    {
        const float FullTurn = 360;
        float part = Math.Clamp(share, 0, 1);
        return new Aim(Yaw + (MathF.IEEERemainder(other.Yaw - Yaw, FullTurn) * part), float.Lerp(Pitch, other.Pitch, part));
    }

    /// <param name="direction">Of length 1, seen from the gun.</param>
    /// <param name="widestYaw">How far the gun turns to either side, or null when it turns all the way.</param>
    public static Aim Along(Vector3 direction, float? widestYaw)
    {
        float yaw = float.RadiansToDegrees(MathF.Atan2(direction.X, direction.Z));
        float pitch = -float.RadiansToDegrees(MathF.Asin(Math.Clamp(direction.Y, -1, 1)));
        return widestYaw is { } widest
            ? new Aim(Math.Clamp(yaw, -widest, widest), Math.Clamp(pitch, LowestPitch, HighestPitch))
            : new Aim(yaw, pitch);
    }
}
