using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Physics;
using WorldsAdrift.Application.World.Resources;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Physics;
using WorldsAdrift.Domain.World.Resources;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>Cuts a tree where a player aims, and lets the part above fall. A part that is small enough to take is not cut any further.</summary>
public sealed class CutTree(
    WorldStage stage, ITreeProtocol protocol, IPhysicsEngine physics, IEventBus events, IWorldEventQueue queue, ResourceOptions options)
    : IEventHandler<EntityShot>
{
    public void Handle(EntityShot @event)
    {
        PlayerEntity player = @event.Session.Player;
        if (@event.Target is not TreeEntity tree || tree is ISalvageable { Yield: not null } || player.TreeAim.Tree != tree.Id)
        {
            return;
        }

        bool wasWhole = tree is StandingTreeEntity { IsDamaged: false };
        int fallen = tree.Cut(player.TreeAim.Section, player.TreeAim.IsUpperHalf);
        if (fallen == 0)
        {
            return;
        }

        stage.Update(tree, protocol.DescribeCut(tree, player));
        Fell(tree, fallen);
        if (wasWhole)
        {
            queue.EnqueueAfter(options.TreeRegrowth, new TreeRegrowthDue((StandingTreeEntity)tree));
        }
    }

    private void Fell(TreeEntity tree, int sections)
    {
        BodyMotion? motion = physics.MotionOf(tree.Id);
        FelledTreeEntity piece = stage.Add(id => new FelledTreeEntity(id, tree, sections));
        if (motion is null)
        {
            events.Publish(new ObstacleChanged(tree, tree.Body));
        }
        else
        {
            events.Publish(new CameLoose(tree.Id, tree.Body, motion));
        }

        events.Publish(new CameLoose(piece.Id, piece.Body, motion ?? BodyMotion.Still(piece.Position, piece.Rotation)));
        queue.EnqueueAfter(options.DebrisLifetime, new DebrisDue(piece));
    }
}
