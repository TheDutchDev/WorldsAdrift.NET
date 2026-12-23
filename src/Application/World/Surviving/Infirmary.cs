using WorldsAdrift.Application.World.Shipbuilding;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Surviving;

/// <summary>Hurts players. Who dies loses the backpack.</summary>
public sealed class Infirmary(
    WorldStage stage, Occupancy occupancy, LiftTool liftTool, Bags bags, Resurrection resurrection, IHealthProtocol protocol)
{
    public void Harm(PlayerSession session, int damage)
    {
        PlayerEntity player = session.Player;
        if (!player.Health.IsAlive || damage <= 0)
        {
            return;
        }

        player.Health.Harm(damage);
        stage.Update(player, protocol.Describe(player.Health));
        if (!player.Health.IsAlive)
        {
            occupancy.End(session);
            liftTool.Release(player);
            bags.Drop(session, withBelt: false);
            stage.Update(player, protocol.ShowDeathScreen(player, resurrection.OptionsOf(player.Character.Uid)));
        }
    }
}
