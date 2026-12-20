using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Islands;
using WorldsAdrift.Domain.World.Physics;
using WorldsAdrift.Domain.World.Resources;

namespace WorldsAdrift.Application.World.Resources;

/// <summary>Puts trees and deposits on their places.</summary>
public sealed class ResourceNursery(
    WorldStage stage,
    IItemCatalog items,
    ITreeCatalog trees,
    IRockCatalog rocks,
    IBodyCatalog bodies,
    IEventBus events,
    ResourceOptions options)
{
    private const string Fuel = "fuel";
    private const string AtlasShard = "atlasShard";
    private const int ScrapsPerDeposit = 5;
    private const int ScrapLooks = 8;

    public void Plant(PrefabSpot spot)
    {
        TreeSpecies species = trees.Get(spot.Prefab);
        StandingTreeEntity tree = stage.Add(id => new StandingTreeEntity(id, species, MaterialOf(species.Wood), spot));
        events.Publish(new ObstacleChanged(tree, tree.Body));
    }

    public void PlaceDeposit(Spot spot)
    {
        if (spot is MetalDepositSpot metal)
        {
            PlaceMetal(metal);
        }
        else
        {
            FuelCradleEntity cradle = stage.Add(id => new FuelCradleEntity(id, spot, bodies.Get("fuelCradle")));
            events.Publish(new ObstacleChanged(cradle, cradle.Body));
            stage.Add(id => new FuelPodEntity(id, cradle, MaterialOf(Fuel), bodies.Get("fuelPod")));
        }
    }

    private void PlaceMetal(MetalDepositSpot spot)
    {
        MetalDepositEntity deposit = stage.Add(id => new MetalDepositEntity(id, spot, rocks.Get(spot.Variant), MaterialOf(spot.Metal)));
        foreach (int slot in Enumerable.Range(0, ScrapsPerDeposit))
        {
            deposit.Pieces.Add(stage.Add(id => Scrap(id, deposit, slot)));
        }

        deposit.Pieces.Add(stage.Add(id => new AtlasShardEntity(
            id, deposit, ScrapsPerDeposit, MaterialOf(AtlasShard), bodies.Get(AtlasShard))));
    }

    private MetalScrapEntity Scrap(EntityId id, MetalDepositEntity deposit, int slot)
    {
        int look = (int)(id.Value % ScrapLooks);
        return new MetalScrapEntity(id, deposit, slot, look, bodies.Get($"scrap{look}"));
    }

    private Material MaterialOf(string itemType) =>
        new(items.Find(itemType) ?? throw new InvalidOperationException($"There is no item '{itemType}'."), options.MaterialQuality);
}
