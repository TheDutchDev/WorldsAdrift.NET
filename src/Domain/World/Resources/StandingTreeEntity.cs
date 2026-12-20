using WorldsAdrift.Domain.World.Islands;

namespace WorldsAdrift.Domain.World.Resources;

public sealed class StandingTreeEntity(EntityId id, TreeSpecies species, Material wood, Spot spot)
    : TreeEntity(id, species, wood, spot.Position, spot.Rotation, species.AllSections)
{
    public bool IsDamaged => SectionCount < Species.Sections;

    public void Regrow() => Sections = Species.AllSections;
}
