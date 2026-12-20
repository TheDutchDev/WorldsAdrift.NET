using WorldsAdrift.Application.World;

namespace WorldsAdrift.Unit.World;

internal sealed class FakePingProtocol : IPingProtocol
{
    public ComponentPayload? Answer(ComponentPayload update) => null;
}
