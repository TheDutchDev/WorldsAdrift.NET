using WorldsAdrift.Domain.Crafting;

namespace WorldsAdrift.Domain.World;

/// <summary>A place to craft that players share. One player at a time can use it.</summary>
public interface IStation : IWorkplace
{
    /// <summary>To whom the materials on it belong.</summary>
    PlayerEntity? Crafter { get; }

    /// <summary>Prepares it for a player. The schematic of the previous player stays on it.</summary>
    Workbench Open(PlayerEntity crafter);
}
