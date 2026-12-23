using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Questing;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Unit.World;

internal sealed class FakeNoteProtocol : INoteProtocol
{
    /// <summary>What the next request notes.</summary>
    public Dictionary<string, string> Notes { get; } = [];

    public IReadOnlyDictionary<string, string> Read(ComponentPayload update) => Notes;

    public ComponentPayload Describe(PlayerEntity player) => new(new ComponentId(1088), []);
}
