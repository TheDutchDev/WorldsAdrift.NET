using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Ships;

namespace WorldsAdrift.Application.World.Shipbuilding;

/// <summary>Keeps track of who moves which ship part.</summary>
public sealed class LiftTool(GameWorld world, WorldStage stage, IShipProtocol ships, ILiftToolProtocol protocol)
{
    public void Take(PlayerEntity player, ShipPartEntity part)
    {
        player.Lifting = part;
        part.Carrier = player;
        stage.Update(player, protocol.Describe(player));
        stage.Update(part, ships.Describe(part));
    }

    /// <summary>
    /// Returns the part that the player was moving. The player's client does not hear about it. It knows already, and its tool
    /// breaks when a message that it carries nothing arrives after it has lifted something else.
    /// </summary>
    public ShipPartEntity? Release(PlayerEntity player)
    {
        if (player.Lifting is not { } part)
        {
            return null;
        }

        player.Lifting = null;
        part.Carrier = null;
        stage.Update(part, ships.Describe(part));
        return part;
    }

    /// <summary>Parts can only be moved near a shipyard that the player may use.</summary>
    public ShipyardEntity? ShipyardFor(PlayerEntity player, WorldPosition position) =>
        world.Entities.OfType<ShipyardEntity>().FirstOrDefault(shipyard => shipyard.IsMember(player) && shipyard.Reaches(position));
}
