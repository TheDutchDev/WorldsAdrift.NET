using System.Numerics;
using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.Ships;
using WorldsAdrift.Domain.World.Physics;
using WorldsAdrift.Domain.World.Ships.Flight;
using WorldsAdrift.Domain.World.Weather;

namespace WorldsAdrift.Domain.World.Ships;

/// <summary>A ship frame with everything that is attached to it.</summary>
public sealed class ShipEntity(EntityId id, ShipFrame frame, WorldPosition position, Quaternion rotation)
    : WorldEntity(id, new Prefab("ShipFrame"), position, rotation), IPhysicalBody
{
    private const float Friction = 0.3f;
    private const float SpinDrag = 1;

    /// <summary>How far above and beside the hull something still counts as aboard, in metres.</summary>
    private static readonly Vector3 Margin = new(2, 5, 2);

    private readonly List<ShipPartEntity> _parts = [];
    private readonly ShipFlight _flight = new(Random.Shared);

    /// <summary>How long it takes to take a frame apart.</summary>
    public static TimeSpan TimeToDissolve { get; } = TimeSpan.FromSeconds(5);

    public ShipFrame Frame { get; } = frame;

    public IReadOnlyList<ShipPartEntity> Parts => _parts;

    public override Condition Condition { get; } = new(ShipFrame.Toughness, frame.Damage);

    /// <summary>For how long it has belonged to nobody while nobody used it.</summary>
    public TimeSpan Neglect { get; set; }

    /// <summary>Whether anyone comes back to life on it. Then it belongs to those players.</summary>
    public bool IsOwned => _parts.Exists(part => part is ReviverEntity { Owner: not null });

    /// <summary>The shipyard that holds it, or null when it is free.</summary>
    public ShipyardEntity? Dock { get; internal set; }

    /// <summary>In kilograms.</summary>
    public float Mass => Frame.Mass + _parts.Sum(part => part.Part.Mass);

    /// <summary>The weight in kilograms that its cores can carry.</summary>
    public float Lift => _parts.Where(part => part.Condition.IsWorking).Sum(part => part.Part.Lift);

    public bool CanFly => Mass <= Lift;

    /// <summary>The centre of mass, seen from the ship.</summary>
    public Vector3 Centre { get; } = new BodyModel("ship", frame.Mass, Drag: 0, Friction, frame.Hull.Blocks).Centre;

    /// <summary>Where the levers of the helm stand.</summary>
    public Steering Steering { get; set; } = Steering.Neutral;

    /// <summary>What moonshine does to its engines.</summary>
    public ShipEffect Boost { get; } = new(duration: TimeSpan.FromSeconds(20), pause: TimeSpan.FromSeconds(60));

    /// <summary>The pulse of its core, which shakes off everybody who hangs on the hull.</summary>
    public ShipEffect Pulse { get; } = new(duration: TimeSpan.FromSeconds(10), pause: TimeSpan.FromSeconds(60));

    public override float ViewDistance => 2000;

    /// <summary>The direction in which it goes, without any tilt.</summary>
    public Quaternion Heading
    {
        get
        {
            Vector3 forward = Vector3.Transform(Vector3.UnitZ, Rotation);
            return Quaternion.CreateFromAxisAngle(Vector3.UnitY, MathF.Atan2(forward.X, forward.Z));
        }
    }

    /// <summary>Whether nobody steers it and nothing pushes it.</summary>
    public bool IsLeftAlone =>
        Steering.Throttle == 0
        && !_parts.Exists(part => part is HelmEntity { User: not null } or SailEntity { IsUnfurled: true, Condition.IsWorking: true } or EngineEntity { Spin: not 0 });

    /// <summary>The generators work together as one tank.</summary>
    public float Fuel => Generators.Sum(generator => generator.Fuel);

    public int FuelCapacity => Generators.Count() * GeneratorEntity.Capacity;

    /// <summary>A frame with only its decks can be taken apart.</summary>
    public bool IsBare => _parts.TrueForAll(part => part is { Type.Kind: ShipPartKind.Deck, CanBeMoved: true });

    /// <summary>Whether someone is taking it apart.</summary>
    public bool IsDissolving { get; set; }

    /// <summary>The air only slows it down when it flies, which depends on its speed.</summary>
    public BodyModel Body => new("ship", Mass, Drag: 0, Friction, Frame.Hull.Blocks) { SpinDrag = SpinDrag };

    private IEnumerable<GeneratorEntity> Generators => _parts.OfType<GeneratorEntity>();

    public bool IsOwnedBy(CharacterUid character) => _parts.Exists(part => part is ReviverEntity reviver && reviver.IsOf(character));

    /// <summary>Whether something in that place is on or in the ship.</summary>
    public bool Carries(WorldPosition position)
    {
        Vector3 place = Vector3.Transform(position - Position, Quaternion.Inverse(Rotation));
        return Vector3.Clamp(place, Frame.Hull.Lowest - Margin, Frame.Hull.Highest + Margin) == place;
    }

    /// <summary>What its parts, the pilot and the air do to it.</summary>
    public Push Fly(BodyMotion motion, Air air, float seconds) => _flight.Fly(this, motion, air, seconds);

    /// <summary>What brings it to its berth.</summary>
    public Push Glide(BodyMotion motion, WorldPosition berth) => _flight.Glide(this, motion, berth);

    public void BurnFuel(float amount)
    {
        foreach (GeneratorEntity generator in Generators)
        {
            float used = MathF.Min(amount, generator.Fuel);
            generator.Fuel -= used;
            amount -= used;
        }
    }

    public IEnumerable<ShipPartEntity> PartsOn(WorldEntity parent) => _parts.Where(part => part.Attachment!.Parent == parent);

    public void Attach(ShipPartEntity part, WorldEntity parent, LocalPlace onParent, LocalPlace onShip)
    {
        part.Attachment?.Ship._parts.Remove(part);
        _parts.Add(part);
        part.AttachTo(new Attachment(this, parent, onParent, onShip));
    }

    public void Release(ShipPartEntity part, WorldPosition position, Quaternion rotation)
    {
        if (_parts.Remove(part))
        {
            part.Detach(position, rotation);
        }
    }

    /// <summary>What has to be remembered to put it back later.</summary>
    public StoredShip ToStoredShip()
    {
        List<ShipPartEntity> parts = ParentsFirst(this);
        return new StoredShip(Frame with { Damage = Condition.Damage }, Position, Rotation, [.. parts.Select(part => Store(part, parts))])
        {
            Neglect = Neglect,
        };
    }

    private static StoredAttachment Store(ShipPartEntity part, List<ShipPartEntity> parts)
    {
        Attachment attachment = part.Attachment!;
        int parent = parts.FindIndex(other => other == attachment.Parent);
        return new StoredAttachment(part.Part, parent < 0 ? null : parent, attachment.OnParent, attachment.OnShip);
    }

    private List<ShipPartEntity> ParentsFirst(WorldEntity parent) =>
        [.. PartsOn(parent).SelectMany(part => ParentsFirst(part).Prepend(part))];
}
