using System.Diagnostics.CodeAnalysis;
using WorldsAdrift.Application.World.Events;

namespace WorldsAdrift.Application.World;

/// <summary>The connected programs. Only used while handling world events, which happens one at a time.</summary>
public sealed class WorldSessions
{
    private readonly Dictionary<ClientId, WorldSession> _sessions = [];

    public IReadOnlyCollection<WorldSession> All => _sessions.Values;

    public IEnumerable<PlayerSession> Players => _sessions.Values.OfType<PlayerSession>();

    public void Open(WorldSession session) => _sessions[session.Client] = session;

    public bool TryGet(ClientId client, [NotNullWhen(true)] out WorldSession? session) => _sessions.TryGetValue(client, out session);

    public PlayerSession? FindPlayer(ClientId client) => _sessions.GetValueOrDefault(client) as PlayerSession;

    public PhysicsSession? FindPhysics(ClientId client) => _sessions.GetValueOrDefault(client) as PhysicsSession;

    /// <summary>Returns the sender's session, if the update is about its own player.</summary>
    public PlayerSession? FindOwner(ComponentUpdateReceived @event) =>
        FindPlayer(@event.Client) is { } session && @event.Entity == session.Player.Id ? session : null;

    public bool TryClose(ClientId client, [NotNullWhen(true)] out WorldSession? session) => _sessions.Remove(client, out session);
}
