using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Resources;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Resources;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>Puts the parts that the physics program cut off a tree into the world, and lets the tree grow again later.</summary>
public sealed class FellTree(
    WorldSessions sessions, WorldStage stage, ITreeProtocol protocol, IWorldEventQueue queue, ResourceOptions options)
    : IEventHandler<ComponentUpdateReceived>, IEventHandler<TreeRegrowthDue>
{
    public void Handle(ComponentUpdateReceived @event)
    {
        if (@event.Update.Id != PhysicsComponents.Tree
            || sessions.FindPhysics(@event.Client) is not { } session
            || session.FindEntity(@event.Entity) is not TreeEntity tree)
        {
            return;
        }

        foreach (FelledPiece piece in protocol.ReadFelledPieces(@event.Update))
        {
            FelledTreeEntity felled = stage.Add(id => new FelledTreeEntity(id, tree, piece));
            queue.EnqueueAfter(options.DebrisLifetime, new DebrisDue(felled));
        }

        if (protocol.ReadSections(@event.Update) is { } sections)
        {
            Follow(tree, sections);
        }
    }

    public void Handle(TreeRegrowthDue @event) => stage.Update(@event.Tree, protocol.Regrow());

    private void Follow(TreeEntity tree, int sections)
    {
        bool wasDamaged = tree is StandingTreeEntity { IsDamaged: true };
        tree.Sections = sections;
        if (!wasDamaged && tree is StandingTreeEntity { IsDamaged: true } standing)
        {
            queue.EnqueueAfter(options.TreeRegrowth, new TreeRegrowthDue(standing));
        }
    }
}
