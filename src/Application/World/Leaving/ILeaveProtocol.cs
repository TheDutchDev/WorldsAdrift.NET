namespace WorldsAdrift.Application.World.Leaving;

public interface ILeaveProtocol
{
    IReadOnlyList<LeaveRequest> Read(ComponentPayload update);

    ComponentPayload CountDown(TimeSpan duration);

    ComponentPayload Goodbye(bool exits);
}
