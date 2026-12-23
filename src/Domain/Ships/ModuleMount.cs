using System.Numerics;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Domain.Ships;

/// <summary>The place for another module.</summary>
/// <param name="Module">What a design calls the module that goes here.</param>
/// <param name="Position">Seen from the module that has this mount.</param>
/// <param name="Rotation">Seen from the module that has this mount.</param>
public sealed record ModuleMount(string Module, Vector3 Position, Quaternion Rotation)
{
    public LocalPlace Place => new(Position, Rotation);
}
