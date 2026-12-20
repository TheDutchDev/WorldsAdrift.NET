using Bossa.Travellers.Materials;
using Bossa.Travellers.Salvaging;
using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Resources;
using WorldsAdrift.Domain.World.Resources;

namespace WorldsAdrift.GameSchema.Resources;

internal sealed class SalvagerProtocol : ISalvagerProtocol
{
    public IReadOnlyList<SalvagerShot> ReadShots(ComponentPayload update)
    {
        var salvager = (MultitoolSalvagerState.Update)ComponentCodec.DeserializeUpdate(update.Id.Value, update.Data);
        return [.. salvager.shotEvent.Select(shot => new SalvagerShot(shot.entityId.ToDomain(), shot.shotCoordinate.ToPosition()))];
    }

    public TreeAim ReadAim(ComponentPayload update, TreeAim previous)
    {
        var cutter = (TreeCutterState.Update)ComponentCodec.DeserializeUpdate(update.Id.Value, update.Data);
        return new TreeAim(
            cutter.treeEntityId.HasValue ? cutter.treeEntityId.Value.ToDomain() : previous.Tree,
            cutter.sectionId.HasValue ? cutter.sectionId.Value : previous.Section,
            cutter.aboveOrBelow.HasValue ? cutter.aboveOrBelow.Value : previous.IsUpperHalf);
    }
}
