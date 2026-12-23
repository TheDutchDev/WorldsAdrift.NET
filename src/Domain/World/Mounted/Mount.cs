using System.Numerics;

namespace WorldsAdrift.Domain.World.Mounted;

/// <summary>Where something is stuck to.</summary>
/// <param name="Parent">What it moves along with.</param>
/// <param name="OnParent">Where it is on the parent.</param>
public sealed record Mount(WorldEntity Parent, LocalPlace OnParent)
{
    public WorldPosition Position => Parent.Position + Vector3.Transform(OnParent.Position, Parent.Rotation);

    public Quaternion Rotation => Parent.Rotation * OnParent.Rotation;
}
