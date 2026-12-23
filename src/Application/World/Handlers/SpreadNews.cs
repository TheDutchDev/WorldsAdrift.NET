using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.Social;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Socialising;
using WorldsAdrift.Domain.Social;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>Shows everyone in the world who belongs together, and tells who it concerns what happened.</summary>
public sealed class SpreadNews(
    WorldSessions sessions, WorldStage stage, SocialService social, ISocialProtocol protocol, IClientGateway gateway)
    : IEventHandler<NewsArrived>
{
    public void Handle(NewsArrived @event)
    {
        foreach (PlayerSession session in sessions.All)
        {
            Affiliation affiliation = social.AffiliationOf(session.Player.Character.Uid);
            if (session.Player.Affiliation != affiliation)
            {
                session.Player.Affiliation = affiliation;
                stage.Update(session.Player, protocol.DescribeAffiliation(session.Player));
            }
        }

        ComponentPayload message = protocol.Deliver(@event.News);
        foreach (PlayerSession session in sessions.All.Where(session => @event.News.Recipients.Contains(session.Player.Character.Uid)))
        {
            gateway.SendCommand(session.Client, session.Player.Id, message);
        }
    }
}
