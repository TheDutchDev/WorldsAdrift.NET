using Bossa.Travellers.Player;
using Improbable.Collections;
using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Leaving;

namespace WorldsAdrift.GameSchema;

internal sealed class LeaveProtocol : ILeaveProtocol
{
    public IReadOnlyList<LeaveRequest> Read(ComponentPayload update)
    {
        var request = (LogoutState.Update)ComponentCodec.DeserializeUpdate(update.Id.Value, update.Data);
        return
        [
            .. request.requestLogout.Select(_ => LeaveRequest.StartCountdown),
            .. request.logOutCleanly.Select(logout => logout.quit ? LeaveRequest.Exit : LeaveRequest.LogOut),
        ];
    }

    public ComponentPayload CountDown(TimeSpan duration) => Payload.Of(new ServerLogoutState.Update().AddLogoutResponse(
        new LogoutResponse(new Option<long>((long)duration.TotalMilliseconds), new Option<string>())));

    public ComponentPayload Goodbye(bool exits) => Payload.Of(
        new ServerLogoutState.Update().SetHasLoggedOut(true).AddCleanLogoutAck(new CleanLogoutAck(exits)));
}
