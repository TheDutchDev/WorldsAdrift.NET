using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Knowing;
using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Lore;

namespace WorldsAdrift.Unit.World;

internal sealed class FakeLoreProtocol : ILoreProtocol
{
    /// <summary>What the next request asks about.</summary>
    public IReadOnlyList<LoreId> Questions { get; set; } = [];

    /// <summary>What the last answer was about.</summary>
    public IReadOnlyCollection<LorePiece> Told { get; private set; } = [];

    public IReadOnlyList<LoreId> ReadQuestions(ComponentPayload update) => Questions;

    public ComponentPayload Describe(IReadOnlyCollection<LorePiece> pieces)
    {
        Told = pieces;
        return new ComponentPayload(new ComponentId(1240), []);
    }

    public ComponentPayload DescribeCollected(Knowledge knowledge, LorePiece piece) => Describe([piece]);
}
