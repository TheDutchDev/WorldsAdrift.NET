using Bossa.Travellers.Craftingstation;
using Bossa.Travellers.Items;
using Bossa.Travellers.Player;
using Bossa.Travellers.Scanning;
using Improbable.Collections;
using WorldsAdrift.Domain.Crafting;
using WorldsAdrift.Domain.World;
using WorldsAdrift.GameSchema.Crafting;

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
        catalog.Add((PlayerEntity _) => new SchematicsLearnerClientState.Data(
            defaultSchematics: [.. schematics.Schematics.Select(schematic => schematic.Id)],
            learnedSchematics: [],
            maxInventorySchematics: 10,
            maxPhysicalSchematics: 20,
            maxCookingSchematics: 10,
            maxClothingSchematics: 10));
        catalog.AddForClient((PlayerEntity _) => new SchematicsUnlearnerState.Data());
        catalog.AddForClient((PlayerEntity _) => new ProxySchematicsClientState.Data());
        catalog.Add((PlayerEntity _) => new ShipHullAgentState.Data(schematics: [], editorId: NoEntity.Id));
        catalog.Add((PlayerEntity _) => new BuilderServerState.Data(carryingPart: NoEntity.Id));
        catalog.Add((PlayerEntity _) => new KnowledgeServerState.Data(
            knowledge: 0, knowledgeNodeUses: [], lifetimeKnowledge: 0, cipherSlotCounts: []));
    }
}
