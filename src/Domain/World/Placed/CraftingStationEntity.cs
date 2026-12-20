using WorldsAdrift.Domain.Crafting;

namespace WorldsAdrift.Domain.World.Placed;

public sealed class CraftingStationEntity(EntityId id, PlacedItem origin) 
    : StationEntity(id, origin, CraftingPlace.AssemblyStation);
