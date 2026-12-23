using Improbable.Collections;
using WorldsAdrift.Application.World;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.GameSchema;

/// <summary>
/// What the client's scripts look up about a player by name: the notes they made themselves, and the databanks that the player
/// already knows.
/// </summary>
internal sealed class PlayerProperties(GameWorld world)
{
    private const string KnownDatabanks = "alreadyScannedDatabanks";

    public Map<string, string> Of(PlayerEntity player)
    {
        IEnumerable<string> known = world.Islands
            .SelectMany(island => island.Databanks)
            .Where(databank => player.Knowledge.Knows(databank.Databank))
            .Select(databank => $"\"ScannableRuin{databank.Id.Value}\"");
        Map<string, string> properties = new() { [KnownDatabanks] = $"[{string.Join(',', known)}]" };
        foreach ((string name, string text) in player.Notes)
        {
            properties[name] = text;
        }

        return properties;
    }
}
