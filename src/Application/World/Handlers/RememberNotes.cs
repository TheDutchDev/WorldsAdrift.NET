using WorldsAdrift.Application.Characters;
using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Questing;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>Keeps which hints the client has shown, so that they do not begin again with every visit.</summary>
public sealed class RememberNotes(WorldSessions sessions, WorldStage stage, INoteProtocol protocol, INoteRepository repository)
    : PlayerRequestHandler(PlayerComponents.Notes, sessions), IEventHandler<CharacterDeleted>
{
    public void Handle(CharacterDeleted @event) => repository.Delete(@event.Character);

    protected override void Handle(PlayerSession session, ComponentPayload update)
    {
        IReadOnlyDictionary<string, string> changes = protocol.Read(update);
        if (changes.Count == 0)
        {
            return;
        }

        PlayerEntity player = session.Player;
        Dictionary<string, string> notes = new(player.Notes);
        foreach ((string name, string text) in changes)
        {
            notes[name] = text;
        }

        player.Notes = notes;
        repository.Save(player.Character.Uid, notes);
        stage.Update(player, protocol.Describe(player));
    }
}
