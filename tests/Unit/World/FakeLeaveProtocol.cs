using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Leaving;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Unit.World;

/// <summary>Every update asks for all there is, in the order in which a player goes through it.</summary>
internal sealed class FakeLeaveProtocol : ILeaveProtocol
{
    public IReadOnlyList<LeaveRequest> Read(ComponentPayload update) => [LeaveRequest.StartCountdown, LeaveRequest.LogOut, LeaveRequest.Exit];

    public ComponentPayload CountDown(TimeSpan duration) => new(new ComponentId((uint)duration.TotalSeconds), []);

    public ComponentPayload Goodbye(bool exits) => new(new ComponentId(exits ? 101u : 100u), []);
}
