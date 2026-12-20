using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Events;

public sealed record PrefabLoaded(ClientId Client, Prefab Prefab);
