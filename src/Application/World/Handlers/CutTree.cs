using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Resources;
using WorldsAdrift.Domain.World.Resources;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>Asks the physics program to cut a tree. A part that is small enough to take is not cut any further.</summary>
public sealed class CutTree(WorldStage stage, ITreeProtocol protocol) : IEventHandler<EntityShot>
{
    public void Handle(EntityShot @event)
    {
        if (@event.Target is TreeEntity tree and not ISalvageable { Yield: not null } && @event.Session.Player.TreeAim.Tree == tree.Id)
        {
            stage.Update(tree, protocol.Cut(tree, @event.Session.Player));
        }
    }
}
