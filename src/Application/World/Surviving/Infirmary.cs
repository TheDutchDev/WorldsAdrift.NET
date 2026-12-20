using System.Numerics;
using WorldsAdrift.Application.World.Shipbuilding;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Surviving;

/// <summary>Hurts and revives players. Who dies keeps everything. In the original, part of it stayed behind in a bag.</summary>
public sealed class Infirmary(GameWorld world, WorldStage stage, Occupancy occupancy, LiftTool liftTool, IHealthProtocol protocol)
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

    public void Revive(PlayerSession session)
    {
        PlayerEntity player = session.Player;
        if (player.Health.IsAlive)
        {
            return;
        }

        player.Health.Restore();
        player.IsComingBack = true;
        player.MoveTo(world.SpawnPoint, Quaternion.Identity, TimeSpan.Zero);
        stage.Update(player, protocol.Revive(player.Health, world.SpawnPoint, world.Island));
        stage.Update(player, protocol.Describe(player.Health));
    }

    /// <summary>The player arrived where it was revived.</summary>
    public void Welcome(PlayerSession session)
    {
        session.Player.IsComingBack = false;
        stage.Update(session.Player, protocol.Welcome());
    }
}
