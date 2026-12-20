using System.Numerics;
using BepuPhysics;
using BepuUtilities;
using WorldsAdrift.Domain.World.Physics;

namespace WorldsAdrift.Physics;

/// <summary>Pulls everything down as hard as in the game.</summary>
internal struct Gravity : IPoseIntegratorCallbacks
{
    private Vector<float> _change;

    public readonly AngularIntegrationMode AngularIntegrationMode => AngularIntegrationMode.Nonconserving;

    public readonly bool AllowSubstepsForUnconstrainedBodies => false;

    public readonly bool IntegrateVelocityForKinematics => false;

    public readonly void Initialize(Simulation simulation)
    {
    }

    public void PrepareForIntegration(float dt) => _change = new Vector<float>(-Earth.Gravity * dt);

    public readonly void IntegrateVelocity(
        Vector<int> bodyIndices, Vector3Wide position, QuaternionWide orientation, BodyInertiaWide localInertia,
        Vector<int> integrationMask, int workerIndex, Vector<float> dt, ref BodyVelocityWide velocity) =>
        velocity.Linear.Y += _change;
}
