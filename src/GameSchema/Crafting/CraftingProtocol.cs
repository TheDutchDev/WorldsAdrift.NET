using Bossa.Travellers.Craftingstation;
using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Crafting;
using WorldsAdrift.Domain.Crafting;
using EntityId = WorldsAdrift.Domain.World.EntityId;

namespace WorldsAdrift.GameSchema.Crafting;

internal sealed class CraftingProtocol(ISchematicCatalog catalog, SlottedMaterials materials) : ICraftingProtocol
{
    private const int AllSlots = -1;

    public IReadOnlyList<WorkbenchChange> Read(EntityId player, ComponentPayload request)
    {
        var update = (PlayerCraftingInteractionState.Update)ComponentCodec.DeserializeUpdate(request.Id.Value, request.Data);
        Improbable.EntityId own = new(player.Value);
        return
        [
            .. Changes(update.returnItemToInventory.Where(item => item.craftingInventoryEntityId == own && item.slotType == CraftingSlotType.Main),
                (workbench, item) => item.slotIndex == AllSlots ? workbench.ReturnAll() : workbench.ReturnMaterial(item.slotIndex)),
            .. Changes(update.setSchematic, (workbench, choice) =>
                workbench.Select(choice.schematicId.HasValue ? catalog.Find(choice.schematicId.Value) : null)),
            .. Changes(update.addItemFromInventory.Where(item => item.craftingInventoryEntityId == own && item.slotType == CraftingSlotType.Main),
                (workbench, item) => workbench.AddMaterial(item.itemId, item.targetSlotIndex)),
            .. Changes(update.startPlayerCrafting, (workbench, _) => workbench.Start()),
        ];
    }

    public ComponentPayload Describe(Workbench workbench) => Payload.Of(new CraftingStationClientState.Update()
        .SetClientSchematicId(workbench.Schematic?.Id ?? string.Empty)
        .SetSlottedMaterials(materials.On(workbench)));

    public ComponentPayload Started(Schematic schematic) => Payload.Of(new CraftingStationClientState.Update()
        .SetItemReadyInSeconds(SecondsOf(schematic))
        .AddCraftingStarted(new CraftingStarted(SecondsOf(schematic), schematic.Id)));

    public ComponentPayload Finished(Schematic schematic) => Payload.Of(new CraftingStationClientState.Update()
        .SetItemReadyInSeconds(0)
        .AddCraftingCompleted(new CraftingCompleted(schematic.Id)));

    private static int SecondsOf(Schematic schematic) => (int)schematic.TimeToCraft.TotalSeconds;

    private static IEnumerable<WorkbenchChange> Changes<TRequest>(IEnumerable<TRequest> requests, Func<Workbench, TRequest, bool> change) =>
        requests.Select<TRequest, WorkbenchChange>(request => workbench => change(workbench, request));
}
