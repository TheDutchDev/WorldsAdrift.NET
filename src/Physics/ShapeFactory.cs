using System.Numerics;
using BepuPhysics;
using BepuPhysics.Collidables;
using BepuUtilities.Memory;
using WorldsAdrift.Domain.World.Physics;

namespace WorldsAdrift.Physics;

/// <summary>Translates the shapes of the game into those of the physics library.</summary>
internal sealed class ShapeFactory(Simulation simulation, BufferPool pool)
{
    private const float ThinnestCapsule = 0.001f;

    /// <summary>Creates a shape around its centre of mass, and returns how far that is from the origin.</summary>
    public TypedIndex CreateMoving(BodyModel body, out BodyInertia inertia, out Vector3 centre)
    {
        CompoundBuilder builder = new(pool, simulation.Shapes, body.Parts.Count);
        float volume = body.Parts.Sum(part => part.Volume);
        foreach (CollisionPart part in body.Parts)
        {
            Add(ref builder, part, body.Mass * part.Volume / volume);
        }

        builder.BuildDynamicCompound(out Buffer<CompoundChild> children, out inertia, out centre);
        builder.Dispose();
        return simulation.Shapes.Add(new Compound(children));
    }

    public TypedIndex CreateStanding(BodyModel body)
    {
        CompoundBuilder builder = new(pool, simulation.Shapes, body.Parts.Count);
        foreach (CollisionPart part in body.Parts)
        {
            Add(ref builder, part, mass: 1);
        }

        builder.BuildKinematicCompound(out Buffer<CompoundChild> children);
        builder.Dispose();
        return simulation.Shapes.Add(new BigCompound(children, simulation.Shapes, pool));
    }

    /// <summary>Only the front of a triangle stops things. The library expects its corners in the opposite order from the game.</summary>
    public TypedIndex CreateGround(IReadOnlyList<Vector3> corners)
    {
        pool.Take(corners.Count / 3, out Buffer<Triangle> triangles);
        for (int i = 0; i < triangles.Length; i++)
        {
            triangles[i] = new Triangle(corners[i * 3], corners[(i * 3) + 2], corners[(i * 3) + 1]);
        }

        return simulation.Shapes.Add(new Mesh(triangles, Vector3.One, pool));
    }

    private static void Add(ref CompoundBuilder builder, CollisionPart part, float mass)
    {
        RigidPose pose = new(part.Position, Quaternion.Normalize(part.Rotation));
        switch (part.Shape)
        {
            case CollisionShape.Box:
                builder.Add(new Box(part.Size.X, part.Size.Y, part.Size.Z), pose, mass);
                break;
            case CollisionShape.Capsule:
                builder.Add(new Capsule(part.Size.X / 2, MathF.Max(ThinnestCapsule, part.Size.Y - part.Size.X)), pose, mass);
                break;
            case CollisionShape.Cylinder:
                builder.Add(new Cylinder(part.Size.X / 2, part.Size.Y), pose, mass);
                break;
            case CollisionShape.Ball:
                builder.Add(new Sphere(part.Size.X / 2), pose, mass);
                break;
            default:
                throw new NotSupportedException($"There is no shape '{part.Shape}'.");
        }
    }
}
