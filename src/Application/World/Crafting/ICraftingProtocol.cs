using WorldsAdrift.Domain.Crafting;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Crafting;

/// <summary>Translates between workbenches and the game's components.</summary>
public interface ICraftingProtocol
{
    /// <summary>Returns the place where the player is going to craft, when that changes.</summary>
    EntityId? ReadPlace(ComponentPayload request);

    /// <summary>Returns the changes the player asks for. Requests about features that are still to be built are left out.</summary>
    IReadOnlyList<WorkbenchRequest> Read(PlayerEntity player, ComponentPayload request);

    ComponentPayload Describe(Workbench workbench);

    /// <summary>Lets the player's client show the station.</summary>
    ComponentPayload Opened(PlayerEntity player, Workbench workbench);

    ComponentPayload Started(Schematic schematic);

    ComponentPayload Finished(Schematic schematic);

    /// <summary>Tells that nothing is left on a station on a ship. Otherwise a stove keeps whistling.</summary>
    ComponentPayload Emptied();
}
