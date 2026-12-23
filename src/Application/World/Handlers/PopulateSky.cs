using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Creatures;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Creatures;
using WorldsAdrift.Domain.World.Physics;

namespace WorldsAdrift.Application.World.Handlers;

public sealed class PopulateSky(
    WorldStage stage, ISpeciesCatalog catalog, IItemCatalog items, IBodyCatalog bodies, Habitats habitats, Random random)
    : IEventHandler<IslandExplored>, IEventHandler<CreatureDue>
{
    private const float YoungestMaturity = 0.6f;

    public void Handle(IslandExplored @event)
    {
        foreach (Species species in catalog.All.Where(species => IsWelcome(species, @event.Island)))
        {
            foreach (int _ in Enumerable.Range(0, species.Herds))
            {
                Herd herd = new(species, @event.Island);
                foreach (int __ in Enumerable.Range(0, species.HerdSize))
                {
                    Add(herd);
                }
            }
        }
    }

    public void Handle(CreatureDue @event) => Add(@event.Herd);

    /// <summary>Nothing attacks new players.</summary>
    private static bool IsWelcome(Species species, IslandEntity island) => !island.Island.IsHaven || species.TerritoryRadius == 0;

    private void Add(Herd herd)
    {
        ItemType meat = items.Find(herd.Species.Meat)
            ?? throw new InvalidOperationException($"There is no item '{herd.Species.Meat}'.");
        float maturity = YoungestMaturity + (random.NextSingle() * (1 - YoungestMaturity));
        WorldPosition arrival = habitats.ArrivalOf(herd);
        herd.Join(stage.Add(id => new CreatureEntity(id, herd, meat, bodies.Get(herd.Species.Body), maturity, arrival)));
    }
}
