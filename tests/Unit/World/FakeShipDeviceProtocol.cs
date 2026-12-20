using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Flying;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Ships;

namespace WorldsAdrift.Unit.World;

internal sealed class FakeShipDeviceProtocol : IShipDeviceProtocol
{
    public ComponentPayload Describe(SailEntity sail) => new(new ComponentId(1114), []);

    public ComponentPayload Describe(LampEntity lamp) => new(new ComponentId(1115), []);

    public ComponentPayload SoundHorn() => new(new ComponentId(1116), []);
}
