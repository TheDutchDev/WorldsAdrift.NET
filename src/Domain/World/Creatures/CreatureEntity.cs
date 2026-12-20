using System.Numerics;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.World.Physics;
using WorldsAdrift.Domain.World.Resources;

namespace WorldsAdrift.Domain.World.Creatures;

/// <param name="meat">What a player can cut off when it is dead.</param>
/// <param name="maturity">How far it has grown, from 0 to 1.</param>
public sealed class CreatureEntity(
    EntityId id, Herd herd, ItemType meat, BodyModel body, float maturity, WorldPosition position)
    : WorldEntity(id, new Prefab(herd.Species.Prefab), position), ISalvageable, IPhysicalBody, IScannable
{
    /// <summary>The client works out whether and how hard a creature hits a player.</summary>
    private const float HitDistance = 1.5f;

    /// <summary>Within this distance, flying away from a player means that the attack missed.</summary>
    private const float MissDistance = 8;

    private bool _isRetreating;

    public Herd Herd { get; } = herd;

    public Species Species => Herd.Species;

    public float Maturity { get; } = maturity;

    /// <summary>Which of the two looks of its species it has.</summary>
    public bool IsMale => Id.Value % 2 == 0;

    public float Health { get; private set; } = herd.Species.Health;

    public bool IsAlive => Health > 0;

    public Flight Flight { get; } = new(herd.Species.Agility);

    public Temper Temper { get; } = new();

    public ItemType Meat { get; } = meat;

    public BodyModel Body { get; } = body;

    public ItemStack? Yield => IsAlive ? null : new ItemStack(Meat, 1);

    public bool Salvage() => false;

    public ScanText Describe() => new(Species.Name, Species.Description);

    public void Wound(float damage) => Health = Math.Max(0, Health - damage);

    public void Fly(TimeSpan elapsed)
    {
        if (Temper.Offender is { } offender)
        {
            Attack(offender);
        }

        LocalPlace next = Flight.Advance(
            new LocalPlace(Vector3.Zero, Rotation),
            Flight.Goal - Position,
            Temper.IsAngry ? Species.TopSpeed : Species.CruisingSpeed,
            elapsed);
        MoveTo(Position + next.Position, next.Rotation, elapsed);
    }

    /// <summary>Dives at the player, flies on to gain height, and comes back.</summary>
    private void Attack(PlayerEntity offender)
    {
        if (_isRetreating && !Flight.IsOver(Position))
        {
            return;
        }

        _isRetreating = false;
        Vector3 distance = offender.Position - Position;
        if (distance.Length() < HitDistance || (distance.Length() < MissDistance && Vector3.Dot(distance, Flight.Velocity) < 0))
        {
            _isRetreating = true;
            Vector3 onward = Vector3.Normalize(Flight.Velocity with { Y = 0 } + (Vector3.UnitY * Species.TopSpeed / 2));
            Flight.GoTo(Position + (onward * Species.RetreatDistance));
        }
        else
        {
            Flight.GoTo(offender.Position);
        }
    }
}
