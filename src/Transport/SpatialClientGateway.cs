using Google.Protobuf;
using WorldsAdrift.Application.World;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Transport.Messages;

namespace WorldsAdrift.Transport;

/// <summary>Sends world operations as SpatialOS messages.</summary>
internal sealed class SpatialClientGateway(ConnectedClients clients) : IClientGateway
{
    private const string ServerName = "server";
    private const uint CommandDeadlineMilliseconds = 5000;

    private uint _lastCommand;

    public void LoadPrefab(ClientId client, Prefab prefab) => Send(client, new ToWorker
    {
        AssetLoadRequest = new AssetLoadRequest { AssetType = "prefab", Name = prefab.Name, Context = prefab.Context, Url = string.Empty },
    });

    public void AddEntity(ClientId client, EntitySnapshot snapshot)
    {
        Send(client, CriticalSection(begins: true));
        Send(client, new ToWorker
        {
            AddEntity = new AddEntity { EntityId = snapshot.Entity.Value, Prefab = snapshot.Prefab.Name, Context = snapshot.Prefab.Context },
        });
        foreach (ComponentPayload component in snapshot.Components)
        {
            Send(client, new ToWorker
            {
                AddComponent = new OpaqueComponentSnapshot
                {
                    EntityId = snapshot.Entity.Value,
                    ComponentId = component.Id.Value,
                    EntityState = ByteString.CopyFrom(component.Data),
                },
            });
        }

        foreach (ComponentId component in snapshot.Authority)
        {
            Send(client, new ToWorker
            {
                DelegateComponent = new OpaqueComponentUpdate { EntityId = snapshot.Entity.Value, ComponentId = component.Value },
            });
        }

        Send(client, CriticalSection(begins: false));
    }

    public void RemoveEntity(ClientId client, EntityId entity) =>
        Send(client, new ToWorker { RemoveEntity = new RemoveEntity { EntityId = entity.Value } });

    public void UpdateComponent(ClientId client, EntityId entity, ComponentPayload update) => Send(client, new ToWorker
    {
        ComponentUpdate = new OpaqueComponentUpdate
        {
            EntityId = entity.Value,
            ComponentId = update.Id.Value,
            EntityComponentUpdate = ByteString.CopyFrom(update.Data),
        },
    });

    public void SendCommand(ClientId client, EntityId target, ComponentPayload command) => Send(client, new ToWorker
    {
        BeginCommand = new BeginCommandToCallee
        {
            RequestId = Interlocked.Increment(ref _lastCommand),
            Request = new CommandRequest
            {
                EntityCommandRequest = new EntityCommandRequest
                {
                    Endpoint = new EntityComponentEndpoint { EntityId = target.Value, ComponentId = command.Id.Value },
                    Payload = ByteString.CopyFrom(command.Data),
                },
            },
            Deadline = new CommandDeadline { DeadlineMs = CommandDeadlineMilliseconds },
            CallerMetadata = new CommandWorkerMetadata { WorkerId = ServerName },
        },
    });

    public void AnswerCommand(ClientId client, uint request, ComponentPayload answer) => Send(client, new ToWorker
    {
        EndCommand = new EndCommandToCaller
        {
            RequestId = request,
            Response = new CommandResponse { EntityCommandResponse = new EntityCommandResponse { Payload = ByteString.CopyFrom(answer.Data) } },
            Status = new CommandStatus { StatusCode = CommandStatus.Types.Code.Ok },
        },
    });

    /// <summary>The client's library holds back everything in a critical section until it has all arrived.</summary>
    private static ToWorker CriticalSection(bool begins) =>
        new() { CriticalSectionBoundary = new CriticalSectionBoundary { InCriticalSection = begins } };

    private void Send(ClientId client, ToWorker message) => clients.Find(client)?.Send(message);
}
