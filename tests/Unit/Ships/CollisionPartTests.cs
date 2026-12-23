using System.Numerics;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Physics;

namespace WorldsAdrift.Unit.Ships;

public sealed class CollisionPartTests
{
    private static readonly Quaternion QuarterTurn = Quaternion.CreateFromAxisAngle(Vector3.UnitZ, MathF.PI / 2);

    [Fact]
    public void The_space_around_parts_takes_their_rotation_into_account()
    {
        CollisionPart lying = new(CollisionShape.Capsule, new Vector3(3, 0, 0), QuarterTurn, new Vector3(1, 6, 1));
        CollisionPart cube = new(CollisionShape.Box, new Vector3(0, 2, 0), Quaternion.Identity, Vector3.One);

        CollisionPart space = CollisionPart.Around([.. lying.Corners, .. cube.Corners]);

        ShapeAssert.Near(new Vector3(2.75f, 1, 0), space.Position);
        ShapeAssert.Near(new Vector3(6.5f, 3, 1), space.Size);
    }

    [Fact]
    public void A_part_moves_along_with_what_it_belongs_to()
    {
        CollisionPart part = new(CollisionShape.Box, new Vector3(1, 0, 0), QuarterTurn, Vector3.One);

        CollisionPart moved = part.At(new LocalPlace(new Vector3(0, 5, 0), QuarterTurn));

        ShapeAssert.Near(new Vector3(0, 6, 0), moved.Position);
        ShapeAssert.Near(new Vector3(0, -1, 0), Vector3.Transform(Vector3.UnitY, moved.Rotation));
    }
}
