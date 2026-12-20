using WorldsAdrift.Application.World;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Unit.World;

internal sealed class FakeReferenceData : IReferenceData
{
    public ComponentPayload Answer { get; } = new(PlayerComponents.ReferenceData, []);
}
