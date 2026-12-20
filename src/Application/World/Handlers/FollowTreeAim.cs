using WorldsAdrift.Application.World.Resources;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>The client tells which part of a tree a player aims at separately from the shot.</summary>
public sealed class FollowTreeAim(WorldSessions sessions, ISalvagerProtocol protocol)
    : PlayerRequestHandler(PlayerComponents.TreeAim, sessions)
{
    protected override void Handle(PlayerSession session, ComponentPayload update) =>
        session.Player.TreeAim = protocol.ReadAim(update, session.Player.TreeAim);
}
