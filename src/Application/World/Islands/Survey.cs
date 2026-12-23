using System.Numerics;
using WorldsAdrift.Domain.World.Islands;

namespace WorldsAdrift.Application.World.Islands;

/// <summary>Divides an island into plots, and hands them out so that nothing stands in the way of anything else.</summary>
internal sealed class Survey
{
    private const float PlotSize = 4;
    private const float PropReach = 4;

    private readonly IReadOnlyList<Plot> _plots;
    private readonly List<(Vector3 Position, float Radius)> _taken = [];

    public Survey(IslandSurface surface, Random random)
    {
        ILookup<(int, int, int), Vector3> props = surface.Props.ToLookup(PropCell);
        Dictionary<(int, int), (Vector3 Position, Vector3 Normal)> highest = [];
        for (int i = 0; i + 2 < surface.Corners.Count; i += 3)
        {
            (Vector3 a, Vector3 b, Vector3 c) = (surface.Corners[i], surface.Corners[i + 1], surface.Corners[i + 2]);
            Vector3 middle = (a + b + c) / 3;
            (int, int) cell = ((int)MathF.Floor(middle.X / PlotSize), (int)MathF.Floor(middle.Z / PlotSize));
            if (!highest.TryGetValue(cell, out (Vector3 Position, Vector3 Normal) known) || known.Position.Y < middle.Y)
            {
                highest[cell] = (middle, Vector3.Normalize(Vector3.Cross(b - a, c - a)));
            }
        }

        Plot[] plots = [.. highest.Values.Select(place => new Plot(place.Position, place.Normal, Clearance(place.Position, props)))];
        random.Shuffle(plots);
        _plots = plots;
    }

    /// <summary>All plots, in no particular order.</summary>
    public IReadOnlyList<Plot> Plots => _plots;

    public void Take(Vector3 position, float radius) => _taken.Add((position, radius));

    /// <summary>Takes plots at random, until there are enough or no more are suitable.</summary>
    /// <param name="count">How many are wanted.</param>
    /// <param name="spacing">The distance to everything that was placed before, in metres.</param>
    /// <param name="clearance">The distance to what the island's maker put there, in metres.</param>
    /// <param name="isSuitable">What is needed of the ground.</param>
    public IReadOnlyList<Plot> Take(int count, float spacing, float clearance, Func<Plot, bool> isSuitable)
    {
        List<Plot> chosen = [];
        foreach (Plot plot in _plots)
        {
            if (chosen.Count == count)
            {
                break;
            }

            if (plot.Clearance >= clearance && isSuitable(plot) && IsFree(plot.Position, spacing))
            {
                Take(plot.Position, spacing);
                chosen.Add(plot);
            }
        }

        return chosen;
    }

    private bool IsFree(Vector3 position, float spacing) =>
        !_taken.Exists(taken => Vector3.DistanceSquared(taken.Position, position) < MathF.Pow(MathF.Max(spacing, taken.Radius), 2));

    private static float Clearance(Vector3 position, ILookup<(int X, int Y, int Z), Vector3> props)
    {
        (int x, int y, int z) = PropCell(position);
        return (from dx in Enumerable.Range(-1, 3)
                from dy in Enumerable.Range(-1, 3)
                from dz in Enumerable.Range(-1, 3)
                from prop in props[(x + dx, y + dy, z + dz)]
                select Vector3.Distance(prop, position)).DefaultIfEmpty(PropReach).Min();
    }

    private static (int X, int Y, int Z) PropCell(Vector3 position) => (
        (int)MathF.Floor(position.X / PropReach), (int)MathF.Floor(position.Y / PropReach), (int)MathF.Floor(position.Z / PropReach));
}
