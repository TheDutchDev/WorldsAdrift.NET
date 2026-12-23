using WorldsAdrift.Application.World.Scanning;
using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.Crafting;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.Ships;
using WorldsAdrift.Domain.World.Ships;

namespace WorldsAdrift.Application.World.Shipbuilding;

/// <summary>Finds out what it takes to build a ship from a blueprint, and whether someone knows how.</summary>
public sealed class BlueprintEstimator(ISchematicCatalog schematics, IDesignCatalog designs, IKnowledgeRepository knowledge)
{
    public BlueprintOrder Estimate(ShipBlueprint blueprint, IReadOnlyCollection<CharacterUid> builders)
    {
        Schematic[] known =
        [
            .. schematics.Schematics.Where(schematic => schematic.IsCommon),
            .. builders.SelectMany(builder => knowledge.Find(builder)?.Memory.Schematics ?? []),
        ];
        return new BlueprintOrder(blueprint, [FrameOf(blueprint), .. GroupsOf(blueprint).Select(group => LineFor(blueprint, group, known))]);
    }

    private static BlueprintLine FrameOf(ShipBlueprint blueprint) =>
        new(FrameRecipe.For(blueprint.Ship.Frame), parts: [], blueprint.Ship.Frame.Materials) { IsEssential = true };

    /// <summary>The places of parts that are the same.</summary>
    private static List<List<int>> GroupsOf(ShipBlueprint blueprint)
    {
        List<List<int>> groups = [];
        for (int index = 0; index < blueprint.Ship.Parts.Count; index++)
        {
            ShipPart part = PartAt(blueprint, index);
            if (groups.Find(group => PartAt(blueprint, group[0]).IsBuiltLike(part)) is { } same)
            {
                same.Add(index);
            }
            else
            {
                groups.Add([index]);
            }
        }

        return groups;
    }

    private BlueprintLine LineFor(ShipBlueprint blueprint, List<int> group, IReadOnlyCollection<Schematic> known)
    {
        ShipPart part = PartAt(blueprint, group[0]);
        Schematic? schematic = known.FirstOrDefault(part.IsBuiltFrom);
        ItemStack[] required =
        [
            .. part.Materials.Select((material, slot) =>
                material with { Amount = group.Sum(index => PartAt(blueprint, index).Materials[slot].Amount) }),
        ];
        return new BlueprintLine(schematic ?? schematics.Schematics.FirstOrDefault(part.IsBuiltFrom) ?? Reconstruct(part), group, required)
        {
            IsKnown = schematic is not null || part.IsDeckOfHull,
            IsEssential = part.IsDeckOfHull,
        };
    }

    /// <summary>Describes how to build a part that nobody here knows.</summary>
    private Schematic Reconstruct(ShipPart part)
    {
        DesignRecipe? recipe = designs.Recipes.FirstOrDefault(recipe => recipe.Part == part.Type.Id && recipe.Rarity == part.Design?.Rarity);
        return new Schematic(
            part.Type.Id,
            part.Type.Name,
            recipe?.Group ?? string.Empty,
            TimeSpan.FromSeconds(recipe?.SecondsToCraft ?? 0),
            new ShipPartProduct(part.Type),
            [.. part.Materials.Select((material, slot) => recipe?.Requirements.ElementAtOrDefault(slot) is { } requirement
                ? new Requirement(requirement.Component, requirement.Material, material.Amount, requirement.Icon)
                : new Requirement("Material", material.Type.Category, material.Amount, material.Type.Icon))])
        {
            Place = CraftingPlace.AssemblyStation,
            Invention = part.Design,
        };
    }

    private static ShipPart PartAt(ShipBlueprint blueprint, int index) => blueprint.Ship.Parts[index].Part;
}
