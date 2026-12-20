using Microsoft.Extensions.Logging;
using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Transport.Messages;

namespace WorldsAdrift.Transport;

/// <summary>Turns a client's messages into world events.</summary>
internal sealed class ClientMessageTranslator(IWorldEventQueue events, ILogger<ClientMessageTranslator> logger)
{
    public void Translate(ClientId client, FromWorker message)
    {
        if (message.AssetLoaded is { } loaded)
        {
            events.Enqueue(new PrefabLoaded(client, new Prefab(loaded.Name, loaded.Context)));
        }

        if (message.ComponentInterest is { } interest)
        {
            IEnumerable<ComponentId> wanted = interest.InterestUpdate
                .Where(entry => entry.Value is { IsInterested: true })
                .Select(entry => new ComponentId(entry.Key));
            events.Enqueue(new ComponentsWanted(client, new EntityId(interest.EntityId), [.. wanted]));
        }

        if (message.ComponentUpdate is { } update)
        {
            ComponentPayload payload = new(new ComponentId(update.ComponentId), update.EntityComponentUpdate.ToByteArray());
            events.Enqueue(new ComponentUpdateReceived(client, new EntityId(update.EntityId), payload));
        }

        if (message.BeginCommand is { Request.EntityCommandRequest: { Endpoint: { } endpoint } request } command)
        {
            ComponentPayload payload = new(new ComponentId(endpoint.ComponentId), request.Payload.ToByteArray());
            events.Enqueue(new CommandReceived(client, command.RequestId, new EntityId(endpoint.EntityId), payload));
        }

        if (message.WorkerLogMessage is { } log)
        {
            logger.LogDebug("Client {Client} reports: {Message}", client.Value, log.RenderedMessage);
        }
    }
}
