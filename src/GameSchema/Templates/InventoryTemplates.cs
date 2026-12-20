using Bossa.Travellers.Inventory;
using Bossa.Travellers.Player;
using Bossa.Travellers.Refdata;
using Improbable.Collections;
using WorldsAdrift.Domain.World;
using WorldsAdrift.GameSchema.Items;

namespace WorldsAdrift.GameSchema.Templates;

internal sealed class InventoryTemplates : IComponentTemplates
{
    private const int AllTools = 30;

    public void AddTo(ComponentTemplateCatalog catalog)
    {
        catalog.Add((PlayerEntity player) => new InventoryState.Data(
            updateSequence: 0,
            jsonData: "{}",
            inventoryList: ClientItems.Of(player.Inventory),
            lockBoxItems: [],
            width: player.Inventory.Grid.Width,
            height: player.Inventory.Grid.Height,
            allowedItems: [],
            hasBelt: true,
            beltRow: player.Inventory.Grid.SeparatorRow ?? 0));
        catalog.AddForClient((PlayerEntity _) => new InventoryModificationState.Data());
        catalog.Add((PlayerEntity player) =>
        {
            WearableUtilities utilities = WearableUtilities.Of(player.Inventory);
            return new WearableUtilsState.Data(utilities.ItemIds, utilities.Healths, utilities.Active);
        });
        catalog.AddForClient((PlayerEntity _) => new ToolState.Data(AllTools));
        catalog.AddForClient((PlayerEntity _) => new ToolRequestState.Data());
        catalog.AddForClient((PlayerEntity _) => new MountedGunShotState.Data());
        catalog.AddForClient((PlayerEntity _) => new ReferenceDataRequestState.Data());
        catalog.Add((PlayerEntity _) => new ReferenceDataState.Data(
            globalEntityId: NoEntity.Id,
            inventoryData: string.Empty,
            scrapItemsDescriptions: [],
            resourcesDescriptions: [],
            schematicsData: "{}",
            customisations: "{}",
            defaultCustomisation: "{}",
            updateSequence: 0,
            referenceDataMap: [],
            isGlobalReferenceDataEntity: true));
    }
}
