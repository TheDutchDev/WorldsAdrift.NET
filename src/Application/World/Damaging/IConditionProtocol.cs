using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Damaging;

/// <summary>Tells how damaged things are.</summary>
public interface IConditionProtocol
{
    IReadOnlyList<ComponentPayload> Describe(WorldEntity entity, Condition condition);

    /// <summary>Lets something break in front of everyone.</summary>
    ComponentPayload DescribeEnd();
}
