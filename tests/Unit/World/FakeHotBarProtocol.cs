using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.HotBars;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Unit.World;

internal sealed class FakeHotBarProtocol : IHotBarProtocol
{
    /// <summary>What the next update selects.</summary>
    public int? SelectedSlot { get; set; }

    public int? ReadSelectedSlot(ComponentPayload update) => SelectedSlot;

    public ComponentPayload Describe(PlayerEntity player) => new(new ComponentId(1212), []);
}
