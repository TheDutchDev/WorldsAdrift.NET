using System.Numerics;
using WorldsAdrift.Domain.World.Physics;

namespace WorldsAdrift.Domain.World.Ships.Flight;

/// <summary>Adds up everything that moves a ship.</summary>
/// <param name="rotation">How the ship is turned.</param>
/// <param name="centre">Its centre of mass, seen from the ship.</param>
internal sealed class ShipForces(Quaternion rotation, Vector3 centre)
{
    /// <summary>A ship does not turn because of a small imbalance, in newton metre.</summary>
    private const float Imbalance = 2500;
    private const float Leverage = 0.5f;

    private readonly Quaternion _toShip = Quaternion.Inverse(rotation);
    private Vector3 _force;
    private Vector3 _turn;
    private Vector3 _imbalance;

    public Push Total => new(_force, Vector3.Transform(_turn + (Balanced(_imbalance) * Leverage), rotation));

    public void Add(Vector3 force) => _force += force;

    /// <summary>Adds a force that a part exerts. It also turns the ship, but never tilts it forward or backward.</summary>
    /// <param name="force">Seen from the world.</param>
    /// <param name="place">Seen from the ship.</param>
    public void AddAt(Vector3 force, Vector3 place)
    {
        _force += force;
        _imbalance += Vector3.Cross(place - centre, Vector3.Transform(force, _toShip)) with { X = 0 };
    }

    /// <param name="torque">Seen from the ship.</param>
    public void Turn(Vector3 torque) => _turn += torque;

    private static Vector3 Balanced(Vector3 torque)
    {
        float strength = torque.Length();
        return strength > Imbalance ? torque * ((strength - Imbalance) / strength) : Vector3.Zero;
    }
}
