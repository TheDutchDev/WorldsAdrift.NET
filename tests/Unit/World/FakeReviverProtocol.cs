using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Surviving;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Ships;

namespace WorldsAdrift.Unit.World;

internal sealed class FakeReviverProtocol : IReviverProtocol
{
    public static ComponentId Reviver { get; } = new(1093);

    public static ComponentId Shock { get; } = new(10_931);

    public static ComponentId Reply { get; } = new(10_921);

    public ComponentPayload Describe(ReviverEntity reviver) => new(Reviver, []);

    public ComponentPayload ShowRevival(bool isEnough) => new(isEnough ? Reviver : Shock, []);

    public ComponentPayload Confirm(ReviverEntity reviver) => new(Reply, []);

    public ComponentPayload Dismiss() => new(Reply, []);

    public ComponentPayload Answer(PlayerEntity player, ReviverEntity? reviver) => new(Reply, []);

    public ComponentPayload Report(PlayerEntity player, ReviverEntity? reviver) => new(Reply, []);
}
