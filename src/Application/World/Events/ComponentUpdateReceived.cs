using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Events;

public sealed record ComponentUpdateReceived(ClientId Client, EntityId Entity, ComponentPayload Update);
