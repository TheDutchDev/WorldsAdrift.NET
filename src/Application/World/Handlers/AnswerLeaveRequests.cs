using WorldsAdrift.Application.World.Leaving;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>The client waits for these answers before it leaves.</summary>
public sealed class AnswerLeaveRequests(WorldSessions sessions, ILeaveProtocol protocol, WorldStage stage, WorldOptions options)
    : PlayerRequestHandler(PlayerComponents.LogoutRequest, sessions)
{
    protected override void Handle(PlayerSession session, ComponentPayload update)
    {
        foreach (LeaveRequest request in protocol.Read(update))
        {
            stage.Update(session.Player, request == LeaveRequest.StartCountdown
                ? protocol.CountDown(options.LogoutCountdown)
                : protocol.Goodbye(exits: request == LeaveRequest.Exit));
        }
    }
}
