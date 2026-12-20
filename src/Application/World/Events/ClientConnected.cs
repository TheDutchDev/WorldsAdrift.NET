using WorldsAdrift.Domain.Characters;

namespace WorldsAdrift.Application.World.Events;

public sealed record ClientConnected(ClientId Client, Character Character);
