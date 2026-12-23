using Bossa.Travellers.Craftingstation;
using Bossa.Travellers.Materials;
using Improbable.Collections;
using WorldsAdrift.Domain.Crafting;
using WorldsAdrift.Domain.Items;

namespace WorldsAdrift.GameSchema.Crafting;

/// <summary>
/// The materials on a workbench in the client's format. The client looks up every slot of the schematic it shows, which can
/// already be another one than the server knows. The list is therefore always as long as the longest schematic.
/// </summary>
internal sealed class SlottedMaterials(ISchematicCatalog catalog, IDesignCatalog designs)
{
    private readonly int _slotCount = catalog.Schematics.Select(schematic => schematic.Requirements.Count)
        .Concat(designs.Recipes.Select(recipe => recipe.Requirements.Count))
        .Max();

    public Improbable.Collections.List<SlottedMaterial> On(Workbench workbench) =>
        [.. Enumerable.Range(0, _slotCount).Select(slot => ToClient(
            slot, workbench.Materials.ElementAtOrDefault(slot), workbench.Dyes.ElementAtOrDefault(slot)))];

    /// <summary>What something is made of.</summary>
    public static Improbable.Collections.List<SlottedMaterial> Of(IReadOnlyList<ItemStack> materials) =>
        [.. materials.Select((material, slot) => ToClient(slot, material, Dye.PigmentOf(material) is null ? null : material))];

    private static SlottedMaterial ToClient(int slot, ItemStack? material, ItemStack? dye) => new(
        slot, ToRawMaterial(material), material?.Amount ?? 0, dye is null ? new Option<RawMaterial>() : ToRawMaterial(dye));

    private static RawMaterial ToRawMaterial(ItemStack? material) => material is null
        ? new RawMaterial(materialTypeId: string.Empty, quality: 0, category: string.Empty, meta: [])
        : new RawMaterial(material.Type.Id, material.Quality, material.Type.Category, new Map<string, string>(material.Properties));
}
