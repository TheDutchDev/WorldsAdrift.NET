using Bossa.Travellers.Blight;
using Bossa.Travellers.Craftingstation;
using Bossa.Travellers.Interact;
using Bossa.Travellers.Inventory;
using Bossa.Travellers.Items;
using Bossa.Travellers.Materials;
using Bossa.Travellers.Misc;
using Bossa.Travellers.Player;
using Bossa.Travellers.Salvaging;
using Improbable.Collections;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Placed;
using WorldsAdrift.GameSchema.Crafting;
using WorldsAdrift.GameSchema.Items;

namespace WorldsAdrift.GameSchema.Templates;

/// <summary>What players put down or lose, and chests.</summary>
internal sealed class PlacedTemplates : IComponentTemplates
{
    private const int Health = 100;

    public void AddTo(ComponentTemplateCatalog catalog)
    {
        AddUse(catalog);
        AddContents(catalog);
        AddCondition(catalog);
        AddStations(catalog);
        catalog.Add((CampfireEntity _) => new CampfireState.Data(elapsedTime: 0, intensity: 1));
        catalog.Add((CampfireEntity _) => new ProxySchematicEnablerState.Data(
            ProxySchematicEnablerType.Campfire, range: 0, schematicIds: [], isActive: false));
    }

    private static void AddUse(ComponentTemplateCatalog catalog)
    {
        catalog.Add((PlacedEntity placed) => Interactions.Of(placed));
        catalog.Add((ChestEntity chest) => Interactions.Of(chest));
        catalog.Add((BagEntity bag) => Interactions.Of(bag));
    }

    private static void AddContents(ComponentTemplateCatalog catalog)
    {
        catalog.Add((StorageEntity storage) => ContainerContents.Of(storage));
        catalog.Add((ChestEntity chest) => ContainerContents.Of(chest));
        catalog.Add((BagEntity bag) => ContainerContents.Of(bag));
    }

    private static void AddCondition(ComponentTemplateCatalog catalog)
    {
        catalog.Add((PlacedEntity placed) => new ItemHealthState.Data(
            placed.Condition?.Left ?? Health, placed.Condition?.Most ?? Health, TowerProtocol.VulnerabilityOf(placed), disableRepair: false));
        catalog.Add((PlacedEntity placed) => new ItemHealthNormalizedState.Data(placed.Condition?.Share ?? 1));
        catalog.Add((PlacedEntity _) => ConditionStates.Lasting);
        catalog.Add((PlacedEntity placed) => ConditionStates.Salvageable(placed.Item, isRepairable: placed.Condition is not null));
    }

    private static void AddStations(ComponentTemplateCatalog catalog)
    {
        catalog.Add((CraftingStationEntity _) => new EmptySpaceQueryState.Data(pendingQuery: new Option<EmptySpaceQuery>()));
        catalog.AddForClient((CraftingStationEntity _) => new EmptySpaceReplyState.Data());
    }
}
