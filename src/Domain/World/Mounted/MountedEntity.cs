using System.Numerics;

namespace WorldsAdrift.Domain.World.Mounted;

/// <summary>Something that a player stuck to something else. It goes wherever that goes.</summary>
public abstract class MountedEntity(EntityId id, Prefab prefab, Mount mount) : WorldEntity(id, prefab, mount.Parent.Position)
{
    public Mount Mount { get; } = mount;

    /// <summary>The ground stays where it is, so what is stuck to that is on its own.</summary>
    public override WorldEntity? Anchor => Mount.Parent is IslandEntity ? null : Mount.Parent;

    public override WorldPosition Position => Mount.Position;

    public override Quaternion Rotation => Mount.Rotation;
}
