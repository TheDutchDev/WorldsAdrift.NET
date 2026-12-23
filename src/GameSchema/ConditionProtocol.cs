using Bossa.Travellers.Items;
using Bossa.Travellers.Ship;
using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Damaging;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Placed;
using WorldsAdrift.Domain.World.Ships;
using WorldsAdrift.GameSchema.Templates;

namespace WorldsAdrift.GameSchema;

internal sealed class ConditionProtocol : IConditionProtocol
{
    public IReadOnlyList<ComponentPayload> Describe(WorldEntity entity, Condition condition) =>
    [
        Payload.Of(new ItemHealthState.Update().SetHealth(condition.Left)),
        Payload.Of(new ItemHealthNormalizedState.Update().SetHealthNormalized(condition.Share)),
        .. entity is TowerEntity || (entity is ShipPartEntity part && ShipPartTemplates.IsBreakable(part))
            ? [Payload.Of(new IsTooDamagedToWorkState.Update().SetIsFunctional(condition.IsWorking))]
            : Array.Empty<ComponentPayload>(),
    ];

    public ComponentPayload DescribeEnd() => Payload.Of(new ItemHealthState.Update().AddItemDeath(default));
}
