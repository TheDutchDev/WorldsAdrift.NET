using System.Diagnostics.CodeAnalysis;
using WorldsAdrift.Application.World.Events;

namespace WorldsAdrift.Application.World;

/// <summary>The connected players. Only used while handling world events, which happens one at a time.</summary>
public sealed class WorldSessions
{
    private readonly Dictionary<ClientId, PlayerSession> _sessions = [];

    public IReadOnlyCollection<PlayerSession> All => _sessions.Values;

    public void Open(PlayerSession session) => _sessions[session.Client] = session;

    public PlayerSession? Find(ClientId client) => _sessions.GetValueOrDefault(client);

    /// <summary>Returns the sender's session, if the update is about its own player.</summary>
    public PlayerSession? FindOwner(ComponentUpdateReceived @event) =>
        Find(@event.Client) is { } session && @event.Entity == session.Player.Id ? session : null;

    public bool TryClose(ClientId client, [NotNullWhen(true)] out PlayerSession? session) => _sessions.Remove(client, out session);
}
