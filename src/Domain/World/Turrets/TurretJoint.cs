using System.Numerics;
using WorldsAdrift.Domain.World.Projectiles;

namespace WorldsAdrift.Domain.World.Turrets;

/// <summary>A part of the model of a turret that the server has to turn.</summary>
/// <param name="Parent">How the part that carries it is turned when the turret looks ahead, seen from the turret.</param>
/// <param name="Rest">How it is turned itself at that time, seen from that part.</param>
/// <param name="Turn">In which direction it moves.</param>
public sealed record TurretJoint(Quaternion Parent, Quaternion Rest, TurretTurn Turn)
{
    /// <summary>Returns its rotation, seen from the part that carries it.</summary>
    public Quaternion RotationFor(Aim aim) =>
        Quaternion.Normalize(Quaternion.Inverse(Parent) * TurnFor(aim) * Parent * Rest);

    private Quaternion TurnFor(Aim aim) => Turn switch
    {
        TurretTurn.Yaw => Quaternion.CreateFromAxisAngle(Vector3.UnitY, float.DegreesToRadians(aim.Yaw)),
        TurretTurn.Pitch => Quaternion.CreateFromAxisAngle(Vector3.UnitX, float.DegreesToRadians(aim.Pitch)),
        _ => Quaternion.Identity,
    };
}
