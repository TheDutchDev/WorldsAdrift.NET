using Improbable.Corelib.Metrics;
using WorldsAdrift.Application.World;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.GameSchema;

internal sealed class PingProtocol : IPingProtocol
{
    public ComponentPayload? Answer(ComponentPayload update)
    {
        if (update.Id == PlayerComponents.LogicPing)
        {
            var ping = (EngineLatency.Update)ComponentCodec.DeserializeUpdate(update.Id.Value, update.Data);
            return ping.enginePingSent is [.., var last]
                ? Payload.Of(new EngineLatencyReply.Update().AddEnginePingReceived(new EnginePingReceived(last.timestampMillis)))
                : null;
        }

        if (update.Id == PlayerComponents.PhysicsPing)
        {
            var ping = (ClientPhysicsLatency.Update)ComponentCodec.DeserializeUpdate(update.Id.Value, update.Data);
            return ping.clientPhysicsPingSent is [.., var last]
                ? Payload.Of(new ClientPhysicsLatencyReply.Update().AddClientPhysicsPingReceived(new ClientPhysicsPingReceived(last.timestampMillis)))
                : null;
        }

        return null;
    }
}
