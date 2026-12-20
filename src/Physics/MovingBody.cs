using System.Numerics;
using BepuPhysics;
using BepuPhysics.Collidables;
using WorldsAdrift.Domain.World.Physics;

namespace WorldsAdrift.Physics;

/// <param name="Handle">Finds the body in the simulation.</param>
/// <param name="Shape">Finds its shape in the simulation.</param>
/// <param name="Centre">The centre of mass, seen from the origin. The simulation puts bodies at their centre of mass.</param>
/// <param name="Drag">The part of its speed that the air takes away every second.</param>
/// <param name="SpinDrag">The part of its spin that it loses every second.</param>
internal sealed record MovingBody(BodyHandle Handle, TypedIndex Shape, Vector3 Centre, float Drag, float SpinDrag)
{
    public bool IsAtRest { get; set; }

    public Push Push { get; set; }
}
