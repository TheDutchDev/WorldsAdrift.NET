using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Resources;

public sealed record SalvagerShot(EntityId Target, WorldPosition Point);
