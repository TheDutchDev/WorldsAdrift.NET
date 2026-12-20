using System.Numerics;
using WorldsAdrift.Domain.Crafting;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.Ships;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Ships;
using WorldsAdrift.Unit.Items;

namespace WorldsAdrift.Unit.Ships;

/// <summary>Puts together ships for tests. Without any other parts there is a core that lifts everything.</summary>
internal sealed class TestShip
{
    private int _nextId = 2;

    public TestShip(int lift = 100_000)
    {
        ShipFrame frame = new("Boat", new HullDrawing().Add(0, 0, 4).ToHull(), [new ItemStack(TestItems.Iron with { Weight = 15 }, 100)]);
        Entity = new ShipEntity(new EntityId(1), frame, new WorldPosition(0, 100, 0), Quaternion.Identity);
        Add(ShipPartKind.Core, Vector3.Zero, lift: lift);
    }

    public ShipEntity Entity { get; }

    public ShipPartEntity Add(ShipPartKind kind, Vector3 place, int lift = 0, int fuel = 0, IReadOnlyDictionary<string, int>? stats = null) =>
        Add(kind, new LocalPlace(place, Quaternion.Identity), lift, fuel, stats);

    public ShipPartEntity Add(ShipPartKind kind, LocalPlace place, int lift = 0, int fuel = 0, IReadOnlyDictionary<string, int>? stats = null)
    {
        ShipPartType type = new(kind.ToString(), kind.ToString(), kind, kind.ToString(), "icon", Resilience: 10, "A part.") { Lift = lift };
        Design? design = stats is null ? null : new Design(Rarity.Common, new Dictionary<string, string>(), stats);
        ShipPart part = new(type, design, [new ItemStack(TestItems.Iron)]) { Fuel = fuel };
        ShipPartEntity entity = part.ToEntity(new EntityId(_nextId++), Entity.Position, Entity.Rotation);
        Entity.Attach(entity, Entity, place, place);
        return entity;
    }
}
