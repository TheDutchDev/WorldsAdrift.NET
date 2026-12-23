using System.Numerics;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Physics;

namespace WorldsAdrift.Domain.Ships;

/// <summary>All modules from which ship parts of one type are put together.</summary>
/// <param name="Part">The id of that type.</param>
/// <param name="Root">What a design calls the module that holds the others.</param>
/// <param name="Turn">How that module is rotated.</param>
public sealed record ModuleKit(string Part, string Root, Quaternion Turn, IReadOnlyList<Module> Modules)
{
    private readonly Dictionary<string, Module> _modules = Modules.ToDictionary(module => module.Id);

    public bool Has(string module) => _modules.ContainsKey(module);

    /// <param name="chosen">The ids of the modules of a design, by what the design calls them.</param>
    public IReadOnlyList<CollisionPart> ShapeOf(IReadOnlyDictionary<string, string> chosen) =>
        [.. ShapeFrom(Root, new LocalPlace(Vector3.Zero, Turn), chosen)];

    private IEnumerable<CollisionPart> ShapeFrom(string name, LocalPlace place, IReadOnlyDictionary<string, string> chosen)
    {
        Module module = _modules[chosen[name]];
        return module.Shape
            .Select(part => part.At(place))
            .Concat(module.Mounts.SelectMany(mount => ShapeFrom(mount.Module, place.Then(mount.Place), chosen)));
    }
}
