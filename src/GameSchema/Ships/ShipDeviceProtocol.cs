using Bossa.Travellers.Ship;
using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Flying;
using WorldsAdrift.Domain.World.Ships;

namespace WorldsAdrift.GameSchema.Ships;

internal sealed class ShipDeviceProtocol : IShipDeviceProtocol
{
    public ComponentPayload Describe(SailEntity sail) => Payload.Of(new SailState.Update().SetUnfurled(sail.IsUnfurled));

    public ComponentPayload Describe(LampEntity lamp) => Payload.Of(new LampState.Update().SetEnabled(lamp.IsLit));

    public ComponentPayload SoundHorn() => Payload.Of(new HornState.Update().AddSoundHorn(default));
}
