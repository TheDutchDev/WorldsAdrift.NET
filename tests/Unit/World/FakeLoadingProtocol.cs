using WorldsAdrift.Application.World;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Unit.World;

internal sealed class FakeLoadingProtocol : ILoadingProtocol
{
    /// <summary>What the next update tells.</summary>
    public bool IsLoaded { get; set; } = true;

    public bool ReadIsLoaded(ComponentPayload update) => IsLoaded;

    public ComponentPayload Pause() => new(new ComponentId(190001), []);

    public IReadOnlyList<ComponentPayload> Begin() => [new(new ComponentId(190002), [])];
}
