using Bossa.Travellers.Craftingstation;
using Bossa.Travellers.Ship;
using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Crafting;
using WorldsAdrift.Domain.Crafting;
using WorldsAdrift.Domain.World;
using EntityId = WorldsAdrift.Domain.World.EntityId;

namespace WorldsAdrift.GameSchema.Crafting;

internal sealed class CraftingProtocol(ISchematicCatalog catalog, SlottedMaterials materials) : ICraftingProtocol
{
    private const int AllSlots = -1;

    public EntityId? ReadPlace(ComponentPayload request) =>
        Read(request).craftingStationEntityId is { HasValue: true } place ? place.Value.ToDomain() : null;

    public IReadOnlyList<WorkbenchRequest> Read(PlayerEntity player, ComponentPayload request)
    {
        PlayerCraftingInteractionState.Update update = Read(request);
        return
        [
            .. update.returnItemToInventory.Where(item => item.slotType == CraftingSlotType.Main)
                .Select(item => new WorkbenchRequest(item.craftingInventoryEntityId.ToDomain(), workbench =>
                    item.slotIndex == AllSlots ? workbench.ReturnAll() : workbench.ReturnMaterial(item.slotIndex))),
            .. update.returnItemToInventory.Where(item => item.slotType == CraftingSlotType.Customization)
                .Select(item => new WorkbenchRequest(item.craftingInventoryEntityId.ToDomain(), workbench => workbench.ReturnDye(item.slotIndex))),
            .. update.setSchematic.Select(choice => new WorkbenchRequest(Place: null, workbench =>
                workbench.Select(choice.schematicId.HasValue ? Find(player, choice.schematicId.Value) : null))),
            .. update.addItemFromInventory.Where(item => item.slotType == CraftingSlotType.Main)
                .Select(item => new WorkbenchRequest(item.craftingInventoryEntityId.ToDomain(), workbench =>
                    workbench.AddMaterial(item.itemId, item.targetSlotIndex))),
            .. update.addItemFromInventory.Where(item => item.slotType == CraftingSlotType.Customization)
                .Select(item => new WorkbenchRequest(item.craftingInventoryEntityId.ToDomain(), workbench =>
                    workbench.AddDye(item.itemId, item.targetSlotIndex))),
            .. update.startPlayerCrafting.Select(_ => new WorkbenchRequest(player.Id, workbench => workbench.Start())),
            .. update.startCrafting.Select(start => new WorkbenchRequest(
                start.craftingEntity.ToDomain(), workbench => workbench.Start())),
        ];
    }

    public ComponentPayload Describe(Workbench workbench) => Payload.Of(new CraftingStationClientState.Update()
        .SetClientSchematicId(ClientSchematics.ReferenceTo(workbench.Schematic))
        .SetPredictedStats(PredictedStats.Of(workbench))
        .SetSlottedMaterials(materials.On(workbench)));

    public ComponentPayload Opened(PlayerEntity player, Workbench workbench) => Payload.Of(new CraftingStationClientState.Update()
        .AddPlayerStartCrafting(new PlayerStartCrafting(player.Id.ToGame(), ClientSchematics.ReferenceTo(workbench.Schematic))));

    public ComponentPayload Started(Schematic schematic) => Payload.Of(new CraftingStationClientState.Update()
        .SetItemReadyInSeconds(SecondsOf(schematic))
        .AddCraftingStarted(new CraftingStarted(SecondsOf(schematic), schematic.Id)));

    public ComponentPayload Finished(Schematic schematic) => Payload.Of(new CraftingStationClientState.Update()
        .SetItemReadyInSeconds(0)
        .AddCraftingCompleted(new CraftingCompleted(schematic.Id)));

    public ComponentPayload Emptied() => Payload.Of(new InventoryItemCraftingStationState.Update().SetItemTaken(true));

    /// <summary>Only finds what the player knows.</summary>
    private Schematic? Find(PlayerEntity player, string id) =>
        player.Knowledge.Memory.Find(id)
        ?? (player.HullDesigns.Find(id) is { } hull ? FrameRecipe.For(hull) : null)
        ?? (catalog.Find(id) is { IsCommon: true } common ? common : null);

    private static int SecondsOf(Schematic schematic) => (int)schematic.TimeToCraft.TotalSeconds;

    private static PlayerCraftingInteractionState.Update Read(ComponentPayload request) =>
        (PlayerCraftingInteractionState.Update)ComponentCodec.DeserializeUpdate(request.Id.Value, request.Data);
}
