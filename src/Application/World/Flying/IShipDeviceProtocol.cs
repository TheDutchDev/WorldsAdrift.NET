using WorldsAdrift.Domain.World.Ships;

namespace WorldsAdrift.Application.World.Flying;

/// <summary>Translates what simple ship parts do into the game's components.</summary>
public interface IShipDeviceProtocol
{
    ComponentPayload Describe(SailEntity sail);

    ComponentPayload Describe(LampEntity lamp);

    ComponentPayload Describe(RadioEntity radio);

    /// <summary>Whether the core of a ship shakes people off.</summary>
    ComponentPayload DescribePulse(ShipEntity ship);

    /// <summary>Lets everyone near hear it.</summary>
    ComponentPayload SoundHorn();
}
