using System.Runtime.CompilerServices;
using BepuPhysics;
using BepuPhysics.Collidables;
using BepuPhysics.CollisionDetection;
using BepuPhysics.Constraints;

namespace WorldsAdrift.Physics;

/// <summary>Everything that can move collides with everything else.</summary>
/// <param name="frictions">How slippery everything is. Of two things that touch, the most slippery one decides.</param>
internal struct ContactRules(CollidableProperty<float> frictions) : INarrowPhaseCallbacks
{
    private const float FastestSeparation = 2;

    private static readonly SpringSettings Hard = new(frequency: 30, dampingRatio: 1);

    public readonly void Initialize(Simulation simulation) => frictions.Initialize(simulation);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly bool AllowContactGeneration(int worker, CollidableReference a, CollidableReference b, ref float speculativeMargin) =>
        a.Mobility == CollidableMobility.Dynamic || b.Mobility == CollidableMobility.Dynamic;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly bool AllowContactGeneration(int worker, CollidablePair pair, int childA, int childB) => true;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly bool ConfigureContactManifold<TManifold>(
        int worker, CollidablePair pair, ref TManifold manifold, out PairMaterialProperties material)
        where TManifold : unmanaged, IContactManifold<TManifold>
    {
        material = new PairMaterialProperties(MathF.Min(frictions[pair.A], frictions[pair.B]), FastestSeparation, Hard);
        return true;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly bool ConfigureContactManifold(int worker, CollidablePair pair, int childA, int childB, ref ConvexContactManifold manifold) => true;

    public readonly void Dispose()
    {
    }
}
