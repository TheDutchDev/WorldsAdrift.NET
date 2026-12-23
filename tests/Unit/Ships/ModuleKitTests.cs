using System.Numerics;
using WorldsAdrift.Domain.Ships;
using WorldsAdrift.Domain.World.Physics;

namespace WorldsAdrift.Unit.Ships;

public sealed class ModuleKitTests
{
    private static readonly Quaternion QuarterTurn = Quaternion.CreateFromAxisAngle(Vector3.UnitZ, MathF.PI / 2);

    [Fact]
    public void Modules_are_put_together_the_way_they_are_mounted()
    {
        ModuleKit kit = new("engine", Root: "Body", QuarterTurn,
        [
            new Module("body1", [Cube], [new ModuleMount("Head", new Vector3(2, 0, 0), QuarterTurn)]),
            new Module("head1", [Cube], [new ModuleMount("Prop", new Vector3(1, 0, 0), Quaternion.Identity)]),
            new Module("head2", [Cube, Cube], []),
            new Module("prop1", [Cube], []),
        ]);

        IReadOnlyList<CollisionPart> shape = kit.ShapeOf(new Dictionary<string, string> { ["Body"] = "body1", ["Head"] = "head1", ["Prop"] = "prop1" });

        Assert.Equal(3, shape.Count);
        Assert.Equal(Vector3.Zero, shape[0].Position);
        ShapeAssert.Near(new Vector3(0, 2, 0), shape[1].Position);
        ShapeAssert.Near(new Vector3(-1, 2, 0), shape[2].Position);
    }

    [Fact]
    public void A_module_can_hold_the_same_one_twice()
    {
        ModuleKit kit = new("wing", Root: "Body", Quaternion.Identity,
        [
            new Module("body", [], [Tip(1), Tip(-1)]),
            new Module("tip", [Cube], []),
        ]);

        IReadOnlyList<CollisionPart> shape = kit.ShapeOf(new Dictionary<string, string> { ["Body"] = "body", ["Tip"] = "tip" });

        Assert.Equal([1, -1], shape.Select(part => part.Position.Y));
    }

    private static CollisionPart Cube { get; } = new(CollisionShape.Box, Vector3.Zero, Quaternion.Identity, Vector3.One);

    private static ModuleMount Tip(float height) => new("Tip", new Vector3(0, height, 0), Quaternion.Identity);
}
