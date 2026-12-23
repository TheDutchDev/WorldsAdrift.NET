using WorldsAdrift.Domain.World.Creatures;

namespace WorldsAdrift.Unit.World;

internal static class TestSpecies
{
    public static Species Manta { get; } = new(
        "manta", "Manta", string.Empty, "MantaRay", "manta", Habitat.Sky, Herds: 1, HerdSize: 2, Health: 50,
        CruisingSpeed: 6, TopSpeed: 12, Agility: 9, TerritoryRadius: 10, RetreatDistance: 25, Meat: "oak");
}
