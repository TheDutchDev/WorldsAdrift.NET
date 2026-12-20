using Bossa.Travellers.Interact;
using WorldsAdrift.Application.World;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.GameSchema;

internal sealed class InteractionProtocol : IInteractionProtocol
{
    public IReadOnlyList<EntityId> ReadUsed(ComponentPayload update)
    {
        var interaction = (InteractAgentState.Update)ComponentCodec.DeserializeUpdate(update.Id.Value, update.Data);
        return [.. interaction.interactWithObject.Select(use => use.target.ToDomain())];
    }
}
