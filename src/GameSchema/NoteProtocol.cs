using Bossa.Travellers.Player;
using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Questing;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.GameSchema;

internal sealed class NoteProtocol(PlayerProperties properties) : INoteProtocol
{
    /// <summary>Which hints were shown, and for how long the player has been getting them. Other names give the client special powers.</summary>
    private static readonly string[] Allowed = ["Tutorial_DisplayedSteps", "Tutorial_StartGracePeriod"];

    public IReadOnlyDictionary<string, string> Read(ComponentPayload update)
    {
        Dictionary<string, string> notes = [];
        var changes = (PlayerPropertiesClientState.Update)ComponentCodec.DeserializeUpdate(update.Id.Value, update.Data);
        foreach (SaveProperty change in changes.saveProperty.Where(change => Allowed.Contains(change.key)))
        {
            notes[change.key] = change.value;
        }

        return notes;
    }

    public ComponentPayload Describe(PlayerEntity player) =>
        Payload.Of(new PlayerPropertiesState.Update().SetProperties(properties.Of(player)));
}
