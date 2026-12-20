using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Ships;

namespace WorldsAdrift.Application.World.Shipbuilding;

/// <summary>Translates between shipyards and the game's components.</summary>
public interface IShipyardProtocol
{
    IReadOnlyList<HullRequest> Read(ComponentPayload request);

    IReadOnlyList<HullRenaming> ReadRenamings(ComponentPayload request);

    /// <summary>What the shipyard shows and who may use it.</summary>
    IReadOnlyList<ComponentPayload> Describe(ShipyardEntity shipyard);

    ComponentPayload Answer(PlayerEntity player, HullRequest request, bool isDone);

    ComponentPayload Answer(HullRenaming renaming, bool isDone);

    ComponentPayload DescribeDesigns(PlayerEntity player);

    /// <summary>Opens or closes the hull editor of the player's client.</summary>
    ComponentPayload DescribeEditing(PlayerEntity player, ShipyardEntity shipyard);

    ComponentPayload DescribeVisit(ShipyardEntity shipyard);
}
