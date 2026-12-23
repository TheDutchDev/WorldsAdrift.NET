using System.Numerics;
using WorldsAdrift.Domain.Ships;

namespace WorldsAdrift.Domain.World.Ships;

public sealed class SailEntity(EntityId id, ShipPart part, WorldPosition position, Quaternion rotation)
    : ShipPartEntity(id, part, position, rotation)
{
    /// <summary>In newton for every metre per second of wind. The original value was never part of the client.</summary>
    public const float Power = 150;

    /// <summary>Even against the wind a sail does something.</summary>
    private const float LeastEffect = 0.3f;

    /// <summary>Makes a sail that has the wind from behind choose a side.</summary>
    private const float SlightlyForward = 1.01f;

    /// <summary>
    /// How long the client may need to show that a sail opens or closes. Before that it seems to do nothing, and when it is
    /// used again meanwhile, the client shows it opening and closing at once.
    /// </summary>
    private static readonly TimeSpan TimeToTurn = TimeSpan.FromSeconds(2.5);

    private DateTimeOffset _ready;

    /// <summary>Whether it catches wind.</summary>
    public bool IsUnfurled { get; private set; }

    /// <summary>Opens or closes it. Returns false when it is still busy with the last time.</summary>
    public bool Turn(DateTimeOffset now)
    {
        if (now < _ready)
        {
            return false;
        }

        _ready = now + TimeToTurn;
        IsUnfurled = !IsUnfurled;
        return true;
    }

    /// <summary>The force in newton, along the length of the ship. Wind from the side does not push the ship aside.</summary>
    public Vector3 ForceIn(Vector3 wind, Quaternion shipRotation)
    {
        if (!IsUnfurled || wind == Vector3.Zero)
        {
            return Vector3.Zero;
        }

        float speed = MathF.Max(wind.Length(), 1);
        Vector3 direction = Vector3.Normalize(wind);
        Vector3 across = AcrossSail(direction, shipRotation * PlaceOnShip.Rotation);
        Vector3 pressure = across * Vector3.Dot(direction, across) * speed * Power;
        Vector3 side = Vector3.Transform(Vector3.UnitX, shipRotation);
        Vector3 force = pressure - (side * Vector3.Dot(side, pressure));
        float least = LeastEffect * speed * Power;
        return force.Length() is > 0 and var strength && strength < least ? force * (least / strength) : force;
    }

    /// <summary>The mast turns the sail so that it stands between the wind and where it points.</summary>
    private static Vector3 AcrossSail(Vector3 wind, Quaternion rotation)
    {
        Vector3 look = Vector3.Transform(
            (Vector3.Transform(Vector3.UnitZ, rotation) * SlightlyForward) - wind, Quaternion.Inverse(rotation));
        return Vector3.Transform(Vector3.Normalize(new Vector3(look.Z, 0, -look.X)), rotation);
    }
}
