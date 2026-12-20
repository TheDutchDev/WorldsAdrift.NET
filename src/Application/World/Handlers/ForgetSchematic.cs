using WorldsAdrift.Application.World.Knowing;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>Makes room for other schematics.</summary>
public sealed class ForgetSchematic(WorldSessions sessions, Teacher teacher, IKnowledgeProtocol protocol, WorldStage stage)
    : PlayerRequestHandler(PlayerComponents.Forgetting, sessions)
{
    protected override void Handle(PlayerSession session, ComponentPayload update)
    {
        foreach (string schematic in protocol.ReadForgetting(update))
        {
            teacher.MakeForget(session.Player, schematic);
        }

        stage.Update(session.Player, protocol.DescribeMemory(session.Player.Knowledge.Memory));
    }
}
