using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.HotBars;

/// <summary>Translates between the hot bar and the game's components.</summary>
public interface IHotBarProtocol
{
    /// <summary>Returns null when the update is not about another slot.</summary>
    int? ReadSelectedSlot(ComponentPayload update);

    /// <summary>Tells what the player has in hand.</summary>
    ComponentPayload Describe(PlayerEntity player);
}
