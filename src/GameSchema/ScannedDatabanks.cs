using Improbable.Collections;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.GameSchema;

/// <summary>Tells the client which databanks a player already knows, as a player property that the client's scripts search.</summary>
internal sealed class ScannedDatabanks(GameWorld world)
{
    private const string Key = "alreadyScannedDatabanks";

    public Map<string, string> PropertiesOf(PlayerEntity player)
    {
        IEnumerable<string> known = world.Islands
            .SelectMany(island => island.Databanks)
            .Where(databank => player.Knowledge.Knows(databank.Databank))
            .Select(databank => $"\"ScannableRuin{databank.Id.Value}\"");
        return new Map<string, string> { [Key] = $"[{string.Join(',', known)}]" };
    }
}
