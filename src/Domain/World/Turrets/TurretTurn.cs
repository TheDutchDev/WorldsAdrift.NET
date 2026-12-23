namespace WorldsAdrift.Domain.World.Turrets;

/// <summary>How a joint of a turret moves along with its aim.</summary>
public enum TurretTurn
{
    /// <summary>It only moves with what it is attached to.</summary>
    None,

    /// <summary>To the left and right.</summary>
    Yaw,

    /// <summary>Up and down.</summary>
    Pitch,
}
