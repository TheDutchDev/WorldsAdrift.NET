using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Crafting;
using WorldsAdrift.Domain.Crafting;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Unit.World;

/// <summary>Uses recognizable ids, which are not those of the game.</summary>
internal sealed class FakeCraftingProtocol : ICraftingProtocol
{
    /// <summary>What the next request asks for.</summary>
    public WorkbenchRequest Request { get; set; } = new(Place: null, _ => false);

    public EntityId? ReadPlace(ComponentPayload request) => null;

    public IReadOnlyList<WorkbenchRequest> Read(PlayerEntity player, ComponentPayload request) => [Request];

    public ComponentPayload Describe(Workbench workbench) => new(new ComponentId(1), []);

    public ComponentPayload Opened(PlayerEntity player, Workbench workbench) => new(new ComponentId(4), []);

    public ComponentPayload Started(Schematic schematic) => new(new ComponentId(2), []);

    public ComponentPayload Finished(Schematic schematic) => new(new ComponentId(3), []);

    public ComponentPayload Emptied() => new(new ComponentId(5), []);
}
