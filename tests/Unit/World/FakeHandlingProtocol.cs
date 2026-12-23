using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Moving;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Physics;

namespace WorldsAdrift.Unit.World;

internal sealed class FakeHandlingProtocol : IHandlingProtocol
{
    public RopePull? Rope { get; set; }

    /// <summary>What the next update does.</summary>
    public Shove? Shove { get; set; }

    public RopePull? RopeOf(PlayerEntity player) => Rope;

    public IReadOnlyList<Shove> ReadShoves(ComponentPayload update) => Shove is { } shove ? [shove] : [];
}
