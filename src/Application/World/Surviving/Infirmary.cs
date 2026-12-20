using WorldsAdrift.Application.World.Shipbuilding;
using WorldsAdrift.Application.World.Travelling;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Surviving;

/// <summary>Hurts and revives players. Who dies keeps everything. In the original, part of it stayed behind in a bag.</summary>
public sealed class Infirmary(
    WorldStage stage, Occupancy occupancy, LiftTool liftTool, Arrivals arrivals, Ferry ferry, IHealthProtocol protocol)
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
            stage.Update(player, protocol.ShowDeathScreen(player.Health));
        }
    }

    public void Revive(PlayerSession session, bool isNearby)
    {
        PlayerEntity player = session.Player;
        if (!player.Health.IsAlive)
        {
            player.Health.Restore();
            ferry.Take(session, isNearby
                ? arrivals.Near(player.Position, player.HasLeftHaven)
                : arrivals.Far(player.Position, player.HasLeftHaven));
            stage.Update(player, protocol.Describe(player.Health));
        }
    }
}
