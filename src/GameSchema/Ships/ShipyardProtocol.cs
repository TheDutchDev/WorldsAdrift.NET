using Bossa.Travellers.Items;
using Bossa.Travellers.Ship.Lock;
using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Shipbuilding;
using WorldsAdrift.Domain.Crafting;
using WorldsAdrift.Domain.Ships;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Ships;
using WorldsAdrift.GameSchema.Crafting;

namespace WorldsAdrift.GameSchema.Ships;

internal sealed class ShipyardProtocol : IShipyardProtocol
{
    private const int NoSlot = -1;

    public static Improbable.Collections.List<ShipHullSchematicData> DesignsOf(PlayerEntity player) =>
        [.. player.HullDesigns.Slots.Select(ToClient)];

    public static ShipHullEditorState.Data EditorOf(ShipyardEntity shipyard) => new(
        active: shipyard.Draft is not null,
        modified: shipyard.Draft?.IsModified ?? false,
        editorId: shipyard.Editor?.Id.ToGame() ?? NoEntity.Id,
        beamsLength: shipyard.Draft?.Hull.BeamsLength ?? 0,
        numberOfDecks: shipyard.Draft?.Hull.Decks.Count ?? 0,
        hullData: shipyard.Draft?.Hull.Data ?? [],
        slotId: shipyard.Draft?.Slot ?? NoSlot,
        hasDirectAccess: true,
        ownerPlayerId: shipyard.Draft?.Owner.Character.Uid.Value ?? string.Empty);

    public static ShipyardState.Data StateOf(ShipyardEntity shipyard) => new(
        active: shipyard.DockedShip is not null,
        dockedShipId: shipyard.DockedShip?.Id.ToGame() ?? NoEntity.Id,
        deployed: true,
        ownerCharacterUid: shipyard.Members.Select(member => member.Value).FirstOrDefault(string.Empty),
        inactivityTimer: 0,
        initialised: true,
        registeredPlayersDeprecated: [],
        registeredCharacterUids: [.. shipyard.Members.Select(member => member.Value)]);

    public IReadOnlyList<HullRequest> Read(ComponentPayload request)
    {
        ShipHullAgentClientState.Update update = ReadUpdate(request);
        return
        [
            .. update.startEditingSchematic.Select(start =>
                new HullRequest(start.editorId.ToDomain(), Number: null, (player, shipyard) => shipyard.BeginEditing(player))),
            .. update.updateShip.Select(change => new HullRequest(change.editorId.ToDomain(), change.id, (player, shipyard) =>
                HullReader.Read(change.data) is { } hull && shipyard.Redraw(player, hull))),
            .. update.stopEditingSchematic.Select(stop =>
                new HullRequest(stop.editorId.ToDomain(), Number: null, (player, shipyard) => shipyard.StopEditing(player))),
            .. update.saveSchematic.Select(save =>
                new HullRequest(save.editorId.ToDomain(), save.id, (player, shipyard) => shipyard.Save(player, save.slot))),
            .. update.unloadSchematic.Select(unload =>
                new HullRequest(unload.editorId.ToDomain(), unload.id, (player, shipyard) => shipyard.Unload(player))),
            .. update.loadSchematic.Select(load =>
                new HullRequest(load.editorId.ToDomain(), load.id, (player, shipyard) => shipyard.Load(player, load.slot))),
            .. update.resetSchematic.Select(reset =>
                new HullRequest(reset.editorId.ToDomain(), reset.id, (player, shipyard) => shipyard.Reset(player, reset.slot))),
        ];
    }

    public IReadOnlyList<HullRenaming> ReadRenamings(ComponentPayload request) =>
        [.. ReadUpdate(request).renameSchematic.Select(rename => new HullRenaming(rename.slot, rename.name, rename.id))];

    public IReadOnlyList<ComponentPayload> Describe(ShipyardEntity shipyard)
    {
        ShipHullEditorStateData editor = EditorOf(shipyard).Value;
        ShipyardStateData state = StateOf(shipyard).Value;
        return
        [
            Payload.Of(new ShipHullEditorState.Update()
                .SetHullData(editor.hullData)
                .SetBeamsLength(editor.beamsLength)
                .SetNumberOfDecks(editor.numberOfDecks)
                .SetSlotId(editor.slotId)
                .SetOwnerPlayerId(editor.ownerPlayerId)
                .SetModified(editor.modified)
                .SetEditorId(editor.editorId)
                .SetActive(editor.active)),
            Payload.Of(new ShipyardState.Update()
                .SetActive(state.active)
                .SetDockedShipId(state.dockedShipId)
                .SetOwnerCharacterUid(state.ownerCharacterUid)
                .SetRegisteredCharacterUids(state.registeredCharacterUids)),
            Payload.Of(BlueprintProtocol.StateOf(shipyard).ToUpdate()),
        ];
    }

    public ComponentPayload Answer(PlayerEntity player, HullRequest request, bool isDone) => Payload.Of(
        request.Number is { } number
            ? new ShipHullEditorState.Update().AddRequestResponse(new ShipHullRequestResponse(number, isDone, player.Id.ToGame()))
            : new ShipHullEditorState.Update());

    public ComponentPayload Answer(HullRenaming renaming, bool isDone) =>
        Payload.Of(new ShipHullAgentState.Update().AddRequestResponse(new ShipHullAgentRequestResponse(renaming.Number, isDone)));

    public ComponentPayload DescribeDesigns(PlayerEntity player) =>
        Payload.Of(new ShipHullAgentState.Update().SetSchematics(DesignsOf(player)));

    public ComponentPayload DescribeEditing(PlayerEntity player, ShipyardEntity shipyard) => Payload.Of(new ShipHullAgentState.Update()
        .SetEditorId(shipyard.Editor == player ? shipyard.Id.ToGame() : NoEntity.Id));

    public ComponentPayload DescribeVisit(ShipyardEntity shipyard) =>
        Payload.Of(new ShipyardVisitorState.Update().SetShipyardId(shipyard.Id.ToGame()));

    private static ShipHullSchematicData ToClient(HullDesign design) => new(
        design.Hull.Data,
        design.Name,
        design.Hull.BeamsLength,
        design.Hull.Decks.Count,
        ClientSchematics.ReferenceTo(FrameRecipe.For(design)),
        design.Id);

    private static ShipHullAgentClientState.Update ReadUpdate(ComponentPayload request) =>
        (ShipHullAgentClientState.Update)ComponentCodec.DeserializeUpdate(request.Id.Value, request.Data);
}
