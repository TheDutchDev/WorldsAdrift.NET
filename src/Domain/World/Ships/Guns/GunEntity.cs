using System.Numerics;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.Ships;
using WorldsAdrift.Domain.World.Projectiles;

namespace WorldsAdrift.Domain.World.Ships.Guns;

/// <summary>A gun on a ship, with a box for its ammunition. One player at a time can fire it or fill the box.</summary>
public abstract class GunEntity(EntityId id, ShipPart part, WorldPosition position, Quaternion rotation)
    : ShipPartEntity(id, part, position, rotation), IContainer
{
    /// <summary>The client and the server do not count time in exactly the same way.</summary>
    private const double Leniency = 0.9;

    /// <summary>The range of a quality, with what the best materials add.</summary>
    private const float WorstStat = 5;
    private const float BestStat = 200;

    /// <summary>With the lowest quality, a gun still fires this often before it is too hot.</summary>
    private const float FewestShots = 15;
    private const float MostShots = 65;

    private DateTimeOffset _lastShot;

    public Inventory Contents { get; } = new(part.Type.Storage ?? throw new ArgumentException("It cannot hold ammunition.", nameof(part)), part.Contents);

    public PlayerEntity? User { get; set; }

    public override LocalPlace? PlaceForUser { get; } = GunnerPlaces.For(part.Design);

    /// <summary>Who aims and fires it.</summary>
    public PlayerEntity? Gunner { get; set; }

    public Aim Aim { get; private set; }

    public BarrelHeat Heat { get; } = new(part.Cooling);

    /// <summary>The time between two shots.</summary>
    public abstract TimeSpan Cooldown { get; }

    /// <summary>The id of the items that it fires.</summary>
    public abstract string Ammunition { get; }

    /// <summary>How far it turns to either side, or null when it turns all the way.</summary>
    public virtual float? WidestYaw => null;

    public float HeatPerShot => BarrelHeat.Overheated / FromStat("overheatLimit", FewestShots, MostShots);

    public override ShipPart Part => base.Part with { Contents = [.. Contents.Items] };

    protected override bool IsInUse => User is not null || !Contents.IsEmpty;

    public bool IsFreeFor(PlayerEntity player) => User is null;

    public void AimAt(WorldPosition target)
    {
        Vector3 distance = target - Position;
        if (distance != Vector3.Zero && float.IsFinite(distance.LengthSquared()))
        {
            Aim = Aim.Along(Vector3.Normalize(Vector3.Transform(distance, Quaternion.Inverse(Rotation))), WidestYaw);
        }
    }

    /// <summary>Uses up ammunition. Returns false when the gun cannot fire.</summary>
    public bool TryFire(DateTimeOffset moment)
    {
        if (Attachment is null
            || !Condition.IsWorking
            || Heat.IsOverheated
            || moment - _lastShot < Cooldown * Leniency
            || Contents.Items.FirstOrDefault(item => item.Stack.Type.Id == Ammunition) is not { } shells
            || Contents.Take(shells.Id, amount: 1) is null)
        {
            return false;
        }

        _lastShot = moment;
        Heat.Rise(HeatPerShot);
        return true;
    }

    /// <summary>The better the quality, the closer to the best value.</summary>
    protected float FromStat(string stat, float worst, float best) =>
        float.Lerp(worst, best, Math.Clamp((base.Part.Stat(stat) - WorstStat) / (BestStat - WorstStat), 0, 1));
}
