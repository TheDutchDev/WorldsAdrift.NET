using Bossa.Travellers.Ship;
using Improbable.Collections;
using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Flying;
using WorldsAdrift.Domain.World.Ships;
using EntityId = Improbable.EntityId;

namespace WorldsAdrift.GameSchema.Ships;

internal sealed class ShipDeviceProtocol : IShipDeviceProtocol
{
    public ComponentPayload Describe(SailEntity sail) => Payload.Of(new SailState.Update().SetUnfurled(sail.IsUnfurled));

    public ComponentPayload Describe(LampEntity lamp) => Payload.Of(new LampState.Update().SetEnabled(lamp.IsLit));

    public ComponentPayload Describe(RadioEntity radio) => Payload.Of(new AllianceRadioState.Update().SetInUseBy(UserOf(radio)));

    public static Option<EntityId> UserOf(RadioEntity radio) =>
        radio.User is { } user ? new Option<EntityId>(user.Id.ToGame()) : new Option<EntityId>();

    public ComponentPayload DescribePulse(ShipEntity ship) => Payload.Of(new ShipAtlasPulseState.Update().SetActiveTime(SecondsOfPulse(ship)));

    /// <summary>Clients count down by themselves.</summary>
    public static int SecondsOfPulse(ShipEntity ship) => ship.Pulse.IsActive ? (int)ship.Pulse.Duration.TotalSeconds : 0;

    public ComponentPayload SoundHorn() => Payload.Of(new HornState.Update().AddSoundHorn(default));
}
