using Bossa.Travellers.Craftingstation;
using Improbable.Collections;
using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Shipbuilding;
using WorldsAdrift.Domain.World.Ships;
using WorldsAdrift.GameSchema.Crafting;

namespace WorldsAdrift.GameSchema.Ships;

internal sealed class BlueprintProtocol : IBlueprintProtocol
{
    public IReadOnlyList<BlueprintRequest> Read(ComponentPayload request)
    {
        var update = (PlayerShipBlueprintInteractionState.Update)ComponentCodec.DeserializeUpdate(request.Id.Value, request.Data);
        return
        [
            .. update.saveBlueprint.Select<SaveBlueprint, BlueprintRequest>(save => (office, session) =>
                office.Save(session, save.targetShipyard.ToDomain(), save.newId)),
            .. update.renameBlueprint.Select<RenameBlueprint, BlueprintRequest>(rename => (office, session) =>
                office.Rename(session, rename.blueprintId, rename.newId)),
            .. update.deleteBlueprint.Select<DeleteBlueprint, BlueprintRequest>(delete => (office, session) =>
                office.Delete(session, delete.blueprintId)),
            .. update.setBlueprintId.Select<SetShipBlueprint, BlueprintRequest>(choice => (office, session) =>
                office.Choose(session, choice.targetEntity.ToDomain(), choice.blueprintId.HasValue ? choice.blueprintId.Value : null)),
            .. update.addItem.Select<AddItemToShipBlueprint, BlueprintRequest>(item => (office, session) =>
                office.Change(session, item.targetEntity.ToDomain(), (order, inventory) =>
                    order.Add(item.itemId, item.schematicSlotIndex, item.materialSlotIndex, inventory))),
            .. update.returnItem.Select<ReturnItemFromShipBlueprint, BlueprintRequest>(item => (office, session) =>
                office.Change(session, item.targetEntity.ToDomain(), (order, inventory) =>
                    order.Return(item.schematicSlotIndex, item.materialSlotIndex, inventory))),
            .. update.returnAllItems.Select<ReturnAllItems, BlueprintRequest>(all => (office, session) =>
                office.Change(session, all.targetShipyard.ToDomain(), (order, inventory) => order.ReturnAll(inventory))),
            .. update.autofillBlueprint.Select<AutoFillBlueprint, BlueprintRequest>(fill => (office, session) =>
                office.Change(session, fill.targetShipyard.ToDomain(), (order, inventory) => order.AutoFill(inventory))),
            .. update.setSchematicEnabled.Select<SetSchematicEnabled, BlueprintRequest>(choice => (office, session) =>
                office.Change(session, choice.targetEntity.ToDomain(), (order, _) => order.SetEnabled(choice.schematicSlotIndex, choice.enabled))),
            .. update.startCrafting.Select<StartCraftingShipBlueprint, BlueprintRequest>(start => (office, session) =>
                office.Start(session, start.targetEntity.ToDomain())),
        ];
    }

    public ComponentPayload Answer(IReadOnlyList<string> names, string? problem)
    {
        GsimShipBlueprintInteractionState.Update answer = new GsimShipBlueprintInteractionState.Update()
            .SetShipBlueprintList(new ShipBlueprintList([.. names]))
            .SetBusy(false);
        return Payload.Of(problem is null ? answer : answer.AddError(new ShipBlueprintErrorEvent(problem)));
    }

    public ComponentPayload Describe(ShipyardEntity shipyard) => Payload.Of(StateOf(shipyard).ToUpdate());

    public static ShipBlueprintCraftingState.Data StateOf(ShipyardEntity shipyard) => new(
        blueprintPrefix: new Option<string>(),
        blueprintId: shipyard.Order is { } order ? order.Name : new Option<string>(),
        schematics: [.. (shipyard.Order?.Lines ?? []).Select(ToClient)],
        craftingTime: (int)(shipyard.Order?.TimeToCraft.TotalSeconds ?? 0),
        characterSchematics: [],
        isCrafting: shipyard.Order?.IsCrafting ?? false);

    private static ShipBlueprintSchematic ToClient(BlueprintLine line, int index) => new(
        ClientSchematics.OnBlueprint(line.Schematic),
        schematicOwnerName: new Option<string>(),
        materials: [.. SlottedMaterials.Of(line.Required).Select((required, slot) => new ShipBlueprintMaterial(
            required, SlottedMaterials.Of(line.Filled[slot]), line.AmountIn(slot)))],
        isEnabled: line.IsEnabled,
        nodeIds: [.. Enumerable.Range(1, line.Count).Select(number => (uint)number)],
        error: line.Fault is { } fault ? ToClient(fault) : new Option<ShipBlueprintError>(),
        gsimSchematicIdHash: index,
        craftingTime: (int)line.TimeToCraft.TotalSeconds);

    private static ShipBlueprintError ToClient(BlueprintFault fault) => fault switch
    {
        BlueprintFault.UnknownSchematic => ShipBlueprintError.SchematicNotFound,
        BlueprintFault.UnneededMaterials => ShipBlueprintError.HasMaterialsButDisabled,
        _ => ShipBlueprintError.MissingMaterials,
    };
}
