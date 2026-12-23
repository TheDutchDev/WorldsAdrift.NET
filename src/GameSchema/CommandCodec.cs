using Improbable.Worker;
using Improbable.Worker.Internal;
using WorldsAdrift.Application.World;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.GameSchema;

/// <summary>Reads and writes commands, which belong to a component just like its updates do.</summary>
internal static class CommandCodec
{
    public static object? DeserializeRequest(ComponentPayload command) =>
        ((GenericCommandObject)ComponentCodec.DeserializeRequest(command.Id.Value, command.Data)).CommandObject;

    public static ComponentPayload RequestOf<TCommand>(ICommandRequest<TCommand> request) where TCommand : ICommandMetaclass, new()
    {
        uint component = new TCommand().ComponentId;
        return new ComponentPayload(new ComponentId(component), ComponentCodec.SerializeRequest(component, request.ToGenericObject()));
    }

    public static ComponentPayload ResponseOf<TCommand>(ICommandResponse<TCommand> response) where TCommand : ICommandMetaclass, new()
    {
        uint component = new TCommand().ComponentId;
        return new ComponentPayload(new ComponentId(component), ComponentCodec.SerializeResponse(component, response.ToGenericObject()));
    }
}
