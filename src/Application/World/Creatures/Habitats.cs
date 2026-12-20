using System.Numerics;
using WorldsAdrift.Application.World.Physics;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Creatures;
using WorldsAdrift.Domain.World.Islands;

namespace WorldsAdrift.Application.World.Creatures;

/// <summary>Knows where creatures like to be. The original had them look around; these only choose among good places.</summary>
public sealed class Habitats(IPhysicsEngine physics, Random random)
{
    private const int Attempts = 8;
    private const int NearbyTrees = 12;
    private const float HerdSpread = 8;
    private const float SmallestIslandRadius = 100;
    private const float LowestFlight = -60;
    private const float HighestFlight = 160;
    private const float LowestAboveTree = 5;
    private const float HighestAboveTree = 12;

    /// <summary>High enough to get out of most valleys.</summary>
    private static readonly Vector3 Escape = new(0, 25, 0);

    /// <summary>Where new creatures appear. Nothing is known yet about what is around them there.</summary>
    public WorldPosition ArrivalOf(Herd herd) =>
        herd.Members is [var leader, ..] ? leader.Position + Spread(HerdSpread)
        : herd.Species.Habitat == Habitat.Trees && TreesOf(herd) is { Count: > 0 } trees ? Above(AnyOf(trees))
        : Over(herd.Home, RadiusOf(herd.Home) * 1.3f);

    /// <summary>Somewhere a creature can go to in a straight line. Goes up when it is surrounded.</summary>
    public WorldPosition DestinationOf(CreatureEntity creature) =>
        Enumerable.Range(0, Attempts)
            .Select(_ => Somewhere(creature))
            .Append(creature.Position + Escape)
            .First(place => place == creature.Position + Escape || !physics.IsBlocked(creature.Position, place));

    private static IReadOnlyList<PrefabSpot> TreesOf(Herd herd) => herd.Home.Layout?.Trees ?? [];

    private static float RadiusOf(IslandEntity island) =>
        (island.Layout?.Trees ?? []).Select(tree => tree.Position.HorizontalDistanceTo(island.Position)).Append(SmallestIslandRadius).Max();

    private WorldPosition Somewhere(CreatureEntity creature)
    {
        if (!creature.Herd.IsLedBy(creature) && creature.Herd.Destination is { } destination)
        {
            return destination + Spread(HerdSpread);
        }

        PrefabSpot[] trees = creature.Species.Habitat == Habitat.Trees
            ? [.. TreesOf(creature.Herd).OrderBy(tree => (tree.Position - creature.Position).LengthSquared()).Take(NearbyTrees)]
            : [];
        return trees.Length > 0
            ? Above(AnyOf(trees))
            : Over(creature.Herd.Home, RadiusOf(creature.Herd.Home) * 1.3f * MathF.Sqrt(random.NextSingle()));
    }

    private WorldPosition Above(PrefabSpot tree) =>
        tree.Position + (Spread(LowestAboveTree) with { Y = Between(LowestAboveTree, HighestAboveTree) });

    private WorldPosition Over(IslandEntity island, float distance)
    {
        (float x, float z) = MathF.SinCos(random.NextSingle() * MathF.Tau);
        return island.Position + new Vector3(x * distance, Between(LowestFlight, HighestFlight), z * distance);
    }

    private PrefabSpot AnyOf(IReadOnlyList<PrefabSpot> trees) => trees[random.Next(trees.Count)];

    private Vector3 Spread(float distance) =>
        new(Between(-distance, distance), Between(-distance, distance), Between(-distance, distance));

    private float Between(float lowest, float highest) => lowest + (random.NextSingle() * (highest - lowest));
}
