using WorldsAdrift.Domain.Crafting;

namespace WorldsAdrift.Domain.World;

/// <summary>Where someone can craft.</summary>
public interface IWorkplace
{
    /// <summary>Null when nobody has used it yet.</summary>
    Workbench? Workbench { get; }
}
