using System.Numerics;
using WorldsAdrift.Domain.World.Islands;
using WorldsAdrift.Domain.World.Projectiles;

namespace WorldsAdrift.Domain.World.Turrets;

/// <summary>Guards an island. It shoots at every player that it sees.</summary>
public sealed class TurretEntity(EntityId id, TurretType type, IslandEntity island, PrefabSpot spot)
    : WorldEntity(id, new Prefab(spot.Prefab), spot.Position, spot.Rotation)
{
    /// <summary>The cosine of the angle between where it points and where it wants to. Beyond that, it does not fire.</summary>
    private const float LeastConfidence = 0.92f;

    private TimeSpan _inMood;
    private TimeSpan _sinceShot;
    private WorldPosition _lastSeen;

    public TurretType Type { get; } = type;

    public IslandEntity Island { get; } = island;

    public override Condition Condition { get; } = new(type.Resilience);

    public TurretMood Mood { get; private set; }

    public Aim Aim { get; private set; }

    public bool IsDeployed => Mood is not (TurretMood.Asleep or TurretMood.Broken);

    public bool HasTarget => Mood is TurretMood.Attacking or TurretMood.Guessing;

    /// <summary>How far it looks. It follows whom it has seen for longer.</summary>
    public float Range => HasTarget ? Type.LostRange : Type.SeenRange;

    public float TargetDistance => (_lastSeen - Pivot).Length();

    public WorldPosition Pivot => Position + Vector3.Transform(Type.Pivot, Rotation);

    public WorldPosition Muzzle => Pivot + (Direction * Type.BarrelLength);

    private Vector3 Direction => DirectionOf(Aim);

    /// <summary>Lets time pass. Returns whether it fires.</summary>
    /// <param name="target">Where the player is that it sees, or null when it sees nobody.</param>
    /// <param name="elapsed">The time since the last time.</param>
    public bool Watch(WorldPosition? target, TimeSpan elapsed)
    {
        _inMood += elapsed;
        _sinceShot += elapsed;
        _lastSeen = target ?? _lastSeen;
        ChangeMood(isTargetSeen: target is not null);
        if (!HasTarget)
        {
            return false;
        }

        Vector3 wanted = Vector3.Normalize(Vector3.Transform(_lastSeen - Pivot, Quaternion.Inverse(Rotation)));
        Aim = Aim.TurnTo(Aim.Along(wanted, widestYaw: null), Type.Agility * (float)elapsed.TotalSeconds);
        if (_sinceShot.TotalSeconds < Type.TimeBetweenShots || Vector3.Dot(Aim.Direction, wanted) < LeastConfidence)
        {
            return false;
        }

        _sinceShot = TimeSpan.Zero;
        return true;
    }

    /// <summary>Where a projectile goes.</summary>
    /// <param name="index">The first one goes straight, the others to the side.</param>
    public Vector3 DirectionOfShot(int index) => DirectionOf(Aim with
    {
        Yaw = Aim.Yaw + index switch
        {
            1 => Type.Spread,
            2 => -Type.Spread,
            _ => 0,
        },
    });

    public void Break() => Enter(TurretMood.Broken);

    public void Rebuild()
    {
        Condition.Mend(Condition.Most);
        Enter(TurretMood.Asleep);
    }

    private void ChangeMood(bool isTargetSeen)
    {
        switch (Mood)
        {
            case TurretMood.Asleep when isTargetSeen:
                Enter(TurretMood.Waking);
                break;
            case TurretMood.Waking when HasPassed(Type.TimeToDeploy):
                Enter(isTargetSeen ? TurretMood.Attacking : TurretMood.Guessing);
                _sinceShot = TimeSpan.FromSeconds(Type.TimeBetweenShots);
                break;
            case TurretMood.Attacking when !isTargetSeen:
                Enter(TurretMood.Guessing);
                break;
            case TurretMood.Guessing or TurretMood.Alert when isTargetSeen:
                Enter(TurretMood.Attacking);
                break;
            case TurretMood.Guessing when HasPassed(Type.TimeToGuess):
                Enter(TurretMood.Alert);
                break;
            case TurretMood.Alert when HasPassed(Type.TimeToClose):
                Enter(TurretMood.Asleep);
                break;
            default:
                break;
        }
    }

    private bool HasPassed(double seconds) => _inMood.TotalSeconds >= seconds;

    private void Enter(TurretMood mood)
    {
        Mood = mood;
        _inMood = TimeSpan.Zero;
    }

    private Vector3 DirectionOf(Aim aim) => Vector3.Transform(aim.Direction, Rotation);
}
