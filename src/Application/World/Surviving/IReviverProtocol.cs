using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Ships;

namespace WorldsAdrift.Application.World.Surviving;

/// <summary>Translates between personal revivers and the game's components.</summary>
public interface IReviverProtocol
{
    /// <summary>Who it belongs to, and its charge.</summary>
    ComponentPayload Describe(ReviverEntity reviver);

    /// <summary>Shows everyone near how it brings someone back.</summary>
    ComponentPayload ShowRevival(bool isEnough);

    /// <summary>Tells players that they are registered now.</summary>
    ComponentPayload Confirm(ReviverEntity reviver);

    /// <summary>Tells players that they are not registered anymore.</summary>
    ComponentPayload Dismiss();

    /// <summary>Answers what a client wants to know about the reviver of its player.</summary>
    ComponentPayload Answer(PlayerEntity player, ReviverEntity? reviver);

    /// <summary>Tells players how their reviver is.</summary>
    ComponentPayload Report(PlayerEntity player, ReviverEntity? reviver);
}
