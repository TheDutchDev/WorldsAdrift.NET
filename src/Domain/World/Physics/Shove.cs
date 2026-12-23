using System.Numerics;

namespace WorldsAdrift.Domain.World.Physics;

/// <summary>A player walks into something loose. The numbers are the game's own.</summary>
/// <param name="Target">What is shoved.</param>
/// <param name="Impulse">How hard, in newton second, in the directions of the world.</param>
/// <param name="Contact">Where, seen from the target.</param>
/// <param name="Speed">How fast the player walks.</param>
public sealed record Shove(EntityId Target, Vector3 Impulse, Vector3 Contact, Vector3 Speed)
{
    private const float StrongestPerKilogram = 100;
    private const float Weakest = 50;
    private const float Strongest = 20_000;

    /// <summary>What the target feels of it. That is nothing when it already moves away faster than the player walks.</summary>
    public Vector3 On(BodyModel body, BodyMotion motion)
    {
        Vector3 lead = motion.Velocity - Speed;
        float strength = Impulse.Length();
        if (strength == 0 || !float.IsFinite(strength) || lead.LengthSquared() * Vector3.Dot(lead, Impulse) >= 1)
        {
            return Vector3.Zero;
        }

        float limit = Math.Clamp(body.Mass * StrongestPerKilogram, Weakest, Strongest);
        return Impulse * (MathF.Min(strength, limit) / strength);
    }
}
