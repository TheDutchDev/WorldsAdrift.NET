using System.Numerics;
using WorldsAdrift.Domain.World.Projectiles;
using WorldsAdrift.Domain.World.Turrets;
using WorldsAdrift.Persistence.Catalogue;

namespace WorldsAdrift.Unit.World;

public sealed class TurretJointTests
{
    /// <summary>What lies between two joints does not move, so the parent of a joint turns with the joint before it.</summary>
    [Fact]
    public void All_joints_together_point_the_barrel()
    {
        Aim aim = new(Yaw: 70, Pitch: -25);

        Assert.All(new TurretCatalog().All, type =>
        {
            Quaternion turned = Quaternion.Identity;
            foreach (TurretJoint joint in type.Joints)
            {
                Quaternion before = joint.Parent * joint.Rest;
                Quaternion after = turned * joint.Parent * joint.RotationFor(aim);
                turned = after * Quaternion.Inverse(before);
            }

            Assert.True((Vector3.Transform(Vector3.UnitZ, turned) - aim.Direction).Length() < 0.01f, type.Prefab);
        });
    }
}
