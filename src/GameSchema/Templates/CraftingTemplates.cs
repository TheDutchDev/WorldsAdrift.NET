using Bossa.Travellers.Craftingstation;
using Bossa.Travellers.Items;
using Bossa.Travellers.Player;
using Bossa.Travellers.Scanning;
using Improbable.Collections;
using WorldsAdrift.Domain.Crafting;
using WorldsAdrift.Domain.World;
using WorldsAdrift.GameSchema.Crafting;
using WorldsAdrift.GameSchema.Ships;

namespace WorldsAdrift.GameSchema.Templates;

internal sealed class CraftingTemplates(ISchematicCatalog schematics, SlottedMaterials materials) : IComponentTemplates
{
    public void AddTo(ComponentTemplateCatalog catalog)
    {
        catalog.AddForClient((PlayerEntity _) => new PlayerCraftingInteractionState.Data(NoEntity.Id, debugMode: false));
        catalog.Add((PlayerEntity player) => new CraftingStationClientState.Data(
            clientSchematicId: string.Empty,
            schematicOwner: string.Empty,
            slottedMaterials: materials.On(player.Workbench),
            ciphers: [],
            itemReadyInSeconds: 0,
            currentWeight: 0,
            predictedStats: new Option<PredictedStatDataExtra>()));
        catalog.Add((PlayerEntity _) => new SchematicsLearnerGSimState.Data(
            learnedSchematics: [], disabledSchematicsReasonMap: [], pendingProfileUpdate: false, schematicsFromEntitlements: []));
        catalog.Add((PlayerEntity player) => new SchematicsLearnerClientState.Data(
            defaultSchematics: [.. schematics.Schematics.Where(schematic => schematic.IsCommon).Select(schematic => schematic.Id)],
            learnedSchematics: ClientSchematics.ReferencesTo(player.Knowledge.Memory.Schematics),
            maxInventorySchematics: player.Knowledge.Memory.SlotsFor(CraftingPlace.Gauntlet),
            maxPhysicalSchematics: player.Knowledge.Memory.SlotsFor(CraftingPlace.AssemblyStation),
            maxCookingSchematics: player.Knowledge.Memory.SlotsFor(CraftingPlace.Fire),
            maxClothingSchematics: player.Knowledge.Memory.SlotsFor(CraftingPlace.Loom)));
        catalog.AddForClient((PlayerEntity _) => new SchematicsUnlearnerState.Data());
        catalog.AddForClient((PlayerEntity _) => new ProxySchematicsClientState.Data());
        catalog.Add((PlayerEntity player) => new ShipHullAgentState.Data(ShipyardProtocol.DesignsOf(player), editorId: NoEntity.Id));
        catalog.Add((PlayerEntity _) => new BuilderServerState.Data(carryingPart: NoEntity.Id));
        catalog.Add((PlayerEntity player) => new KnowledgeServerState.Data(
            player.Knowledge.Points, KnowledgeProtocol.UsesOf(player.Knowledge), player.Knowledge.LifetimePoints,
            KnowledgeProtocol.CipherSlotsOf(player.Knowledge)));
    }
}
