using Improbable.Worker;
using WorldsAdrift.Application.World;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.GameSchema;

internal static class Payload
{
    public static ComponentPayload Of<TComponent>(IComponentUpdate<TComponent> update) where TComponent : IComponentMetaclass
    {
        uint component = GameComponents.IdOf<TComponent>();
        return new ComponentPayload(new ComponentId(component), ComponentCodec.SerializeUpdate(component, update));
    }
}
