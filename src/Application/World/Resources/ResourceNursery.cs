using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.World.Islands;
using WorldsAdrift.Domain.World.Resources;

namespace WorldsAdrift.Application.World.Resources;

/// <summary>Puts trees and deposits on their places.</summary>
public sealed class ResourceNursery(WorldStage stage, IItemCatalog items, ITreeCatalog trees, ResourceOptions options)
{
    private const string Fuel = "fuel";
    private const string AtlasShard = "atlasShard";
    private const int ScrapsPerDeposit = 5;

    public void Plant(PrefabSpot spot)
    {
        TreeSpecies species = trees.Get(spot.Prefab);
        stage.Add(id => new StandingTreeEntity(id, species, MaterialOf(species.Wood), spot));
    }

    public void PlaceDeposit(Spot spot)
    {
        if (spot is MetalDepositSpot metal)
        {
            PlaceMetal(metal);
        }
        else
        {
            FuelCradleEntity cradle = stage.Add(id => new FuelCradleEntity(id, spot));
            stage.Add(id => new FuelPodEntity(id, cradle, MaterialOf(Fuel)));
        }
    }

    private void PlaceMetal(MetalDepositSpot spot)
    {
        MetalDepositEntity deposit = stage.Add(id => new MetalDepositEntity(id, spot, MaterialOf(spot.Metal)));
        foreach (int slot in Enumerable.Range(0, ScrapsPerDeposit))
        {
            deposit.Pieces.Add(stage.Add(id => new MetalScrapEntity(id, deposit, slot)));
        }

        deposit.Pieces.Add(stage.Add(id => new AtlasShardEntity(id, deposit, ScrapsPerDeposit, MaterialOf(AtlasShard))));
    }

    private Material MaterialOf(string itemType) =>
        new(items.Find(itemType) ?? throw new InvalidOperationException($"There is no item '{itemType}'."), options.MaterialQuality);
}
