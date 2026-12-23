using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Shooting;
using WorldsAdrift.Application.World.Surviving;

namespace WorldsAdrift.Application.World.Handlers;

public sealed class ShootPlayer(WorldSessions sessions, WorldStage stage, IFirearmProtocol protocol, Infirmary infirmary, Truce truce)
    : IEventHandler<BulletHit>
{
    public void Handle(BulletHit @event)
    {
        if (sessions.All.FirstOrDefault(session => session.Player == @event.Target) is { } victim
            && !truce.ProtectsPlayersAt(victim.Player.Position))
        {
            stage.Update(victim.Player, protocol.ShowWound(@event.Session.Player, @event.Impact, @event.Damage));
            infirmary.Harm(victim, @event.Damage);
        }
    }
}
