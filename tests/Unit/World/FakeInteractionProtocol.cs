using WorldsAdrift.Application.World;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Unit.World;

internal sealed class FakeInteractionProtocol : IInteractionProtocol
{
    /// <summary>What the next update uses.</summary>
    public EntityId? Used { get; set; }

    public IReadOnlyList<EntityId> ReadUsed(ComponentPayload update) => Used is { } used ? [used] : [];
}
