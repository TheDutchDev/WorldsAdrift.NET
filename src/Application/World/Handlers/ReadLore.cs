using WorldsAdrift.Application.World.Knowing;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Lore;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>Tells a client what the pieces in the player's log book say.</summary>
public sealed class ReadLore(WorldSessions sessions, ILoreLibrary library, ILoreProtocol protocol, WorldStage stage)
    : PlayerRequestHandler(PlayerComponents.LoreRequest, sessions)
{
    protected override void Handle(PlayerSession session, ComponentPayload update)
    {
        LorePiece[] pieces = [.. protocol.ReadQuestions(update).Where(session.Player.Knowledge.Lore.Contains).Select(library.Find).OfType<LorePiece>()];
        if (pieces.Length > 0)
        {
            stage.Update(session.Player, protocol.Describe(pieces));
        }
    }
}
