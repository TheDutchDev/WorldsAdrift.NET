using System.Net;
using System.Net.Sockets;
using Microsoft.Extensions.Logging;
using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Transport.Messages;

namespace WorldsAdrift.Transport;

/// <summary>Gives every client its own port, so it is always clear who is at the other end of a connection.</summary>
internal sealed class WorldGate(
    ConnectedClients clients,
    ClientMessageTranslator translator,
    IWorldEventQueue events,
    IClientSettings settings,
    TransportOptions options,
    ILogger<WorldGate> logger) : IWorldGate, IDisposable
{
    private readonly CancellationTokenSource _stopping = new();

    public WorldEntrance Open(Character character, int streamCount)
    {
        TcpListener listener = new(IPAddress.Parse(options.Address), port: 0);
        listener.Start();
        _ = Serve(listener, character, streamCount);
        return new WorldEntrance(options.Address, ((IPEndPoint)listener.LocalEndpoint).Port);
    }

    public void Dispose()
    {
        _stopping.Cancel();
        _stopping.Dispose();
    }

    private async Task Serve(TcpListener listener, Character character, int streamCount)
    {
        CancellationToken stopping = _stopping.Token;
        List<NetworkStream> streams = [];
        try
        {
            using (listener)
            {
                await Accept(listener, streams, streamCount, stopping);
            }

            await Converse(new ClientConnection(clients.NextId(), streams), character, stopping);
        }
        catch (Exception exception) when (exception is IOException or OperationCanceledException)
        {
            logger.LogInformation("The connection of {Name} ended: {Reason}", character.Name, exception.Message);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "The connection of {Name} failed.", character.Name);
        }
        finally
        {
            streams.ForEach(stream => stream.Dispose());
        }
    }

    private async Task Accept(TcpListener listener, List<NetworkStream> streams, int streamCount, CancellationToken stopping)
    {
        using CancellationTokenSource timeout = CancellationTokenSource.CreateLinkedTokenSource(stopping);
        timeout.CancelAfter(options.ConnectTimeout);
        while (streams.Count < streamCount)
        {
            Socket socket = await listener.AcceptSocketAsync(timeout.Token);
            socket.NoDelay = true;
            streams.Add(new NetworkStream(socket, ownsSocket: true));
        }
    }

    private async Task Converse(ClientConnection connection, Character character, CancellationToken stopping)
    {
        clients.Add(connection);
        connection.Send(new ToWorker
        {
            ConfigurationUpdate = new UpdateWorkerConfiguration
            {
                IsCompleteList = true,
                WorkerId = $"client-{connection.Client.Value}",
                WorkerFlag = { settings.Values.Select(setting => new WorkerFlag { Name = setting.Key, Value = setting.Value }) },
            },
        });
        events.Enqueue(new ClientConnected(connection.Client, character));
        try
        {
            await connection.Run(message => translator.Translate(connection.Client, message), stopping);
        }
        finally
        {
            clients.Remove(connection.Client);
            events.Enqueue(new ClientDisconnected(connection.Client));
        }
    }
}
