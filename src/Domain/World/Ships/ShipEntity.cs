using System.Numerics;
using WorldsAdrift.Domain.Ships;
using WorldsAdrift.Domain.World.Physics;
using WorldsAdrift.Domain.World.Ships.Flight;

namespace WorldsAdrift.Domain.World.Ships;

/// <summary>A ship frame with everything that is attached to it.</summary>
public sealed class ShipEntity(EntityId id, ShipFrame frame, WorldPosition position, Quaternion rotation)
    : WorldEntity(id, new Prefab("ShipFrame"), position, rotation), IPhysicalBody
{
    private const float Friction = 0.3f;
    private const float SpinDrag = 1;

    private readonly List<ShipPartEntity> _parts = [];
    private readonly ShipFlight _flight = new();

    public ShipFrame Frame { get; } = frame;

    public IReadOnlyList<ShipPartEntity> Parts => _parts;

    /// <summary>The shipyard that holds it, or null when it is free.</summary>
    public ShipyardEntity? Dock { get; internal set; }

    /// <summary>In kilograms.</summary>
    public float Mass => Frame.Mass + _parts.Sum(part => part.Part.Mass);

    /// <summary>The weight in kilograms that its cores can carry.</summary>
    public float Lift => _parts.Sum(part => part.Type.Lift);

    public bool CanFly => Mass <= Lift;

    /// <summary>The centre of mass, seen from the ship.</summary>
    public Vector3 Centre { get; } = new BodyModel("ship", frame.Mass, Drag: 0, Friction, frame.Hull.Blocks).Centre;

    /// <summary>Where the levers of the helm stand.</summary>
    public Steering Steering { get; set; } = Steering.Neutral;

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
        && !_parts.Exists(part => part is HelmEntity { User: not null } or SailEntity { IsUnfurled: true } or EngineEntity { Spin: not 0 });

    /// <summary>The generators work together as one tank.</summary>
    public float Fuel => Generators.Sum(generator => generator.Fuel);

    public int FuelCapacity => Generators.Count() * GeneratorEntity.Capacity;

    /// <summary>A frame with only its decks can be taken apart.</summary>
    public bool IsBare => _parts.TrueForAll(part => part is { Type.Kind: ShipPartKind.Deck, CanBeMoved: true });

    /// <summary>The air only slows it down when it flies, which depends on its speed.</summary>
    public BodyModel Body => new("ship", Mass, Drag: 0, Friction, Frame.Hull.Blocks) { SpinDrag = SpinDrag };

    private IEnumerable<GeneratorEntity> Generators => _parts.OfType<GeneratorEntity>();

    /// <summary>What its parts, the pilot and the wind do to it.</summary>
    public Push Fly(BodyMotion motion, Vector3 wind, float seconds) => _flight.Fly(this, motion, wind, seconds);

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
}
