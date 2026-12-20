using System.Net;
using System.Net.Sockets;
using Microsoft.Extensions.Logging;
using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Transport.Messages;

namespace WorldsAdrift.Transport;

/// <summary>Gives every program its own port, so it is always clear who is at the other end of a connection.</summary>
internal sealed class WorldGate(
    ConnectedClients clients,
    ClientMessageTranslator translator,
    IWorldEventQueue events,
    TransportOptions options,
    ILogger<WorldGate> logger) : IWorldGate, IDisposable
{
    private readonly CancellationTokenSource _stopping = new();

    public WorldEntrance Open(Character character, int streamCount) =>
        Open(character.Name ?? "a player", streamCount, client => events.Enqueue(new ClientConnected(client, character)));

    public WorldEntrance OpenForPhysics(int streamCount) =>
        Open("the physics program", streamCount, client => events.Enqueue(new PhysicsConnected(client)));

    public void Dispose()
    {
        _stopping.Cancel();
        _stopping.Dispose();
    }

    private WorldEntrance Open(string guest, int streamCount, Action<ClientId> announce)
    {
        TcpListener listener = new(IPAddress.Parse(options.Address), port: 0);
        listener.Start();
        _ = Serve(listener, guest, streamCount, announce);
        return new WorldEntrance(options.Address, ((IPEndPoint)listener.LocalEndpoint).Port);
    }

    private async Task Serve(TcpListener listener, string guest, int streamCount, Action<ClientId> announce)
    {
        CancellationToken stopping = _stopping.Token;
        List<NetworkStream> streams = [];
        try
        {
            using (listener)
            {
                await Accept(listener, streams, streamCount, stopping);
            }

            await Converse(new ClientConnection(clients.NextId(), streams), announce, stopping);
        }
        catch (Exception exception) when (exception is IOException or OperationCanceledException)
        {
            logger.LogInformation("The connection of {Guest} ended: {Reason}", guest, exception.Message);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "The connection of {Guest} failed.", guest);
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

    private async Task Converse(ClientConnection connection, Action<ClientId> announce, CancellationToken stopping)
    {
        clients.Add(connection);
        connection.Send(new ToWorker
        {
            ConfigurationUpdate = new UpdateWorkerConfiguration { IsCompleteList = true, WorkerId = $"client-{connection.Client.Value}" },
        });
        announce(connection.Client);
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
