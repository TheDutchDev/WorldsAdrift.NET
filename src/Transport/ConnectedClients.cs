using System.Collections.Concurrent;
using WorldsAdrift.Application.World;

namespace WorldsAdrift.Transport;

internal sealed class ConnectedClients
{
    private readonly ConcurrentDictionary<ClientId, ClientConnection> _connections = [];
    private long _lastId;

    public ClientId NextId() => new(Interlocked.Increment(ref _lastId));

    public void Add(ClientConnection connection) => _connections[connection.Client] = connection;

    public void Remove(ClientId client) => _connections.TryRemove(client, out _);

    public ClientConnection? Find(ClientId client) => _connections.GetValueOrDefault(client);
}
