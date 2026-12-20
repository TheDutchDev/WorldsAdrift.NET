using WorldsAdrift.Domain.Crafting;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Crafting;

/// <summary>Translates between the workbench and the game's components.</summary>
public interface ICraftingProtocol
{
    /// <summary>Returns the changes the player asks for. Requests about features that are still to be built are left out.</summary>
    IReadOnlyList<WorkbenchChange> Read(EntityId player, ComponentPayload request);

    ComponentPayload Describe(Workbench workbench);

    ComponentPayload Started(Schematic schematic);

    ComponentPayload Finished(Schematic schematic);
}
