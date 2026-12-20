namespace WorldsAdrift.Application.World.Surviving;

public interface IMealProtocol
{
    /// <summary>Whether the player ate some of it.</summary>
    bool ReadBite(ComponentPayload update);

    /// <summary>Tells how often the player can still eat from it.</summary>
    ComponentPayload DescribeRest(int amount);
}
