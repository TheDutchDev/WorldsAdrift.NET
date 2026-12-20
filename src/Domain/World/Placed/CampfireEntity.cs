using WorldsAdrift.Domain.Crafting;

namespace WorldsAdrift.Domain.World.Placed;

public sealed class CampfireEntity(EntityId id, PlacedItem origin) 
    : StationEntity(id, origin, CraftingPlace.Fire);
