using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Questing;

public interface INoteProtocol
{
    /// <summary>Only returns the notes that a client may make.</summary>
    IReadOnlyDictionary<string, string> Read(ComponentPayload update);

    ComponentPayload Describe(PlayerEntity player);
}
