using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Resources;
using WorldsAdrift.Domain.World.Resources;

namespace WorldsAdrift.Unit.World;

internal sealed class FakeSalvagerProtocol : ISalvagerProtocol
{
    /// <summary>What the next updates tell.</summary>
    public List<SalvagerShot> Shots { get; } = [];

    public TreeAim Aim { get; set; } = TreeAim.None;

    public IReadOnlyList<SalvagerShot> ReadShots(ComponentPayload update) => [.. Shots];

    public TreeAim ReadAim(ComponentPayload update, TreeAim previous) => Aim;
}
