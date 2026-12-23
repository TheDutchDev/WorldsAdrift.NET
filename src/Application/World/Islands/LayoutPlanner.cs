using System.Numerics;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Islands;
using WorldsAdrift.Domain.World.Resources;
using WorldsAdrift.Domain.World.Turrets;

namespace WorldsAdrift.Application.World.Islands;

/// <summary>
/// Chooses places for everything on an island. The original server did so as well, with a bit of luck, so nobody can tell where
/// things were. The random numbers depend on the island only.
/// </summary>
public sealed class LayoutPlanner(ITreeCatalog trees, ITurretCatalog turrets) : IIslandLayouts
{
    private const int Rocks = 3;
    private const int DatabankLooks = 3;

    /// <summary>In metres. A grove is a place with the same kind of trees.</summary>
    private const float GroveSize = 90;

    private const float ShelterRadius = 20;

    public IslandLayout For(Island island, IslandSurface surface)
    {
        Random random = new(SeedOf(island.Id));
        Survey survey = new(surface, random);
        float hectares = survey.Plots.Count(plot => plot.CanBeReached) * 16 / 10_000f;

        Spot? chamber = island.HasRevivalChamber ? RevivalChamberOn(survey, random) : null;
        if (island.IsHaven)
        {
            survey.Take(Haven.Wreck.Position - WorldPosition.Origin, ShelterRadius);
            survey.Take(Haven.Teleporter.Position - WorldPosition.Origin, ShelterRadius);
        }

        Spot landing = LandingOn(survey);
        string[] species = [.. trees.All.Where(tree => island.Woods.Contains(tree.Wood)).Select(tree => tree.Id)];
        string[] metals = [.. island.Metals.Keys];
        return new IslandLayout(
            Trees: species.Length == 0 ? [] : [.. survey.Take(Amount(hectares, 9, 10, 130), 8, 3, plot => plot.IsFlat)
                .Select(plot => new PrefabSpot(Grove(plot, species, random), Sunk(plot, 0.15f), Upright(random)))],
            MetalDeposits: metals.Length == 0 ? [] : [.. survey.Take(Amount(hectares, 2, 6, 36), 12, 3, plot => plot.CanBeReached)
                .Select((plot, i) => new MetalDepositSpot(
                    $"metal_deposit_composite_light_0{random.Next(Rocks) + 1}", metals[i % metals.Length], Sunk(plot, 0.2f), Tilted(plot, random)))],
            FuelDeposits: [.. survey.Take(Amount(hectares, 1.2f, 4, 24), 12, 3, plot => plot.CanBeReached)
                .Select(plot => new Spot(Sunk(plot, 0), Tilted(plot, random)))],
            Chests: [.. survey.Take(Amount(hectares, 0.4f, 2, 8), 20, 2, plot => plot.IsFlat)
                .Select(plot => new PrefabSpot(
                    island.Culture == Culture.Kioki ? "LootChest_Kioki" : "LootChest_001", Sunk(plot, 0), Tilted(plot, random)))],
            Databanks: [.. survey.Take(island.Databanks, 20, 3, plot => plot.IsFlat)
                .Select((plot, i) => new PrefabSpot($"DataBank_00{(i % DatabankLooks) + 1}", Sunk(plot, 0.2f), Upright(random)))])
        {
            Landing = landing,
            RevivalChamber = chamber,
            Turrets = island.HasTurrets ? TurretsOn(island, survey, random, Amount(hectares, 0.6f, 3, 10), chamber is null ? [landing] : [landing, chamber]) : [],
            Treasure = survey.Take(1, 10, 3, plot => plot.IsFlat)
                .Select(plot => new Spot(Sunk(plot, 0), Upright(random))).FirstOrDefault(landing),
        };
    }

    /// <summary>They cannot see the places where players arrive.</summary>
    private PrefabSpot[] TurretsOn(Island island, Survey survey, Random random, int count, Spot[] arrivals)
    {
        const float Margin = 10;
        TurretType[] types = [.. turrets.All.Where(type => type.LowestTier <= island.Tier && island.Tier <= type.HighestTier)];
        return types.Length == 0 ? [] :
        [
            .. from index in Enumerable.Range(0, count)
               let type = types[index % types.Length]
               from plot in survey.Take(1, 15, 3, plot => plot.IsFlat && arrivals.All(arrival =>
                   (WorldPosition.Origin + plot.Position - arrival.Position).Length() > type.SeenRange + Margin))
               select new PrefabSpot(
                   island.Culture == Culture.Kioki ? type.KiokiPrefab ?? type.Prefab : type.Prefab, Sunk(plot, 0), Upright(random)),
        ];
    }

    /// <summary>
    /// A level place without anything higher around it, because the door is ten metres up. The original took the highest ground.
    /// </summary>
    private static Spot RevivalChamberOn(Survey survey, Random random)
    {
        const float Surroundings = 24;
        const int Candidates = 60;
        Plot best = survey.Plots
            .Where(plot => plot.IsFlat)
            .OrderByDescending(plot => plot.Position.Y)
            .Take(Math.Max(Candidates, survey.Plots.Count / 3))
            .Where((_, index) => index % Math.Max(1, survey.Plots.Count / 3 / Candidates) == 0)
            .DefaultIfEmpty(survey.Plots.MaxBy(plot => plot.Position.Y)!)
            .MinBy(plot => Unevenness(plot, survey.Plots, Surroundings))!;
        survey.Take(best.Position, ShelterRadius);
        return new Spot(WorldPosition.Origin + best.Position, Upright(random));
    }

    /// <summary>What rises above a place counts more than what falls away from it.</summary>
    private static float Unevenness(Plot middle, IReadOnlyList<Plot> plots, float radius)
    {
        const float RiseFactor = 2;
        float worst = 0;
        foreach (Plot plot in plots)
        {
            Vector3 distance = plot.Position - middle.Position;
            if ((distance with { Y = 0 }).LengthSquared() < radius * radius)
            {
                worst = MathF.Max(worst, distance.Y > 0 ? distance.Y * RiseFactor : -distance.Y);
            }
        }

        return worst;
    }

    /// <summary>Level open ground near the middle.</summary>
    private static Spot LandingOn(Survey survey)
    {
        const float Space = 6;
        const float Height = 1.5f;
        Plot? plot = survey.Plots.Where(plot => plot is { IsFlat: true, Clearance: >= 3 })
            .MinBy(plot => (plot.Position with { Y = 0 }).LengthSquared());
        Vector3 ground = plot?.Position ?? Vector3.Zero;
        survey.Take(ground, Space);
        return new Spot(WorldPosition.Origin + ground + new Vector3(0, Height, 0), Quaternion.Identity);
    }

    private static int Amount(float hectares, float perHectare, int fewest, int most) =>
        Math.Clamp((int)(hectares * perHectare), fewest, most);

    /// <summary>Two of the island's kinds of trees in every grove.</summary>
    private static string Grove(Plot plot, string[] species, Random random)
    {
        int grove = ((int)MathF.Floor(plot.Position.X / GroveSize) * 3) + ((int)MathF.Floor(plot.Position.Z / GroveSize) * 5) + random.Next(2);
        return species[((grove % species.Length) + species.Length) % species.Length];
    }

    private static WorldPosition Sunk(Plot plot, float depth) => WorldPosition.Origin + (plot.Position - (plot.Normal * depth));

    private static Quaternion Upright(Random random) => Quaternion.CreateFromAxisAngle(Vector3.UnitY, random.NextSingle() * MathF.Tau);

    private static Quaternion Tilted(Plot plot, Random random)
    {
        Vector3 axis = Vector3.Cross(Vector3.UnitY, plot.Normal);
        Quaternion tilt = Quaternion.Normalize(new Quaternion(axis, 1 + plot.Normal.Y));
        return tilt * Upright(random);
    }

    /// <summary>The same after every start, unlike a hash code.</summary>
    private static int SeedOf(string id) => id.Aggregate(17, (seed, letter) => unchecked((seed * 31) + letter));
}
