using WorldsAdrift.Domain.World.Creatures;

namespace WorldsAdrift.Application.World.Creatures;

public interface ICreatureProtocol
{
    /// <summary>Shows whether it is angry.</summary>
    IReadOnlyList<ComponentPayload> DescribeMood(CreatureEntity creature);

    ComponentPayload DescribeHealth(CreatureEntity creature);

    IReadOnlyList<ComponentPayload> DescribeDeath(CreatureEntity creature);
}
