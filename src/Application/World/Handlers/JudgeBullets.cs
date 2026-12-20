using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Shooting;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>The client tells what it hit. This checks whether that is possible.</summary>
public sealed class JudgeBullets(WorldSessions sessions, WorldStage stage, IFirearmProtocol protocol, IEventBus events)
    : PlayerRequestHandler(PlayerComponents.BulletImpact, sessions)
{
    /// <summary>In metres. Both can move while the message is under way, and large things are hit far from their middle.</summary>
    private const float Tolerance = 10;

    protected override void Handle(PlayerSession session, ComponentPayload update)
    {
        PlayerEntity shooter = session.Player;
        if (shooter is not { Health.IsAlive: true, Ammunition: > 0, SelectedItem.Stack.Type.Firearm: { } firearm })
        {
            return;
        }

        foreach (BulletImpact impact in protocol.ReadImpacts(update))
        {
            if (session.FindEntity(impact.Target) is { } target
                && (target is IslandEntity || (target.Position - shooter.Position).Length() < firearm.Range + Tolerance))
            {
                stage.Relay(session, shooter, protocol.ShowImpact(shooter, impact));
                events.Publish(new BulletHit(session, target, impact, (int)(firearm.Damage * impact.DamageMultiplier)));
            }
        }
    }
}
