using System.Numerics;
using WorldsAdrift.Application.World.Islands;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Islands;

namespace WorldsAdrift.Unit.World;

public sealed class LayoutPlannerTests
{
    private static readonly Island Here = FakeWorldAtlas.IslandAt("42", WorldPosition.Origin) with
    {
        Metals = new Dictionary<string, int> { ["iron"] = 3, ["tin"] = 2 },
        Woods = ["oak"],
        Databanks = 5,
        HasRevivalChamber = true,
    };

    private readonly LayoutPlanner _planner = new(new FakeTreeCatalog(), new FakeTurretCatalog());

    [Fact]
    public void An_island_gets_everything_that_belongs_there()
    {
        IslandLayout layout = _planner.For(Here, Field());

        Assert.NotEmpty(layout.Trees);
        Assert.Equal(["iron", "tin"], layout.MetalDeposits.Select(deposit => deposit.Metal).Distinct().Order());
        Assert.NotEmpty(layout.FuelDeposits);
        Assert.NotEmpty(layout.Chests);
        Assert.Equal(5, layout.Databanks.Count);
        Assert.NotNull(layout.RevivalChamber);
    }

    [Fact]
    public void Turrets_do_not_change_anything_else_and_leave_newcomers_alone()
    {
        IslandLayout guarded = _planner.For(Here with { HasTurrets = true }, Field());

        Assert.Empty(_planner.For(Here, Field()).Turrets);
        Assert.Equal(_planner.For(Here, Field()).Trees, guarded.Trees);
        Assert.NotEmpty(guarded.Turrets);
        Assert.All(guarded.Turrets, turret => Assert.True((turret.Position - guarded.Landing.Position).Length() > 30));
        Assert.All(guarded.Turrets, turret => Assert.True((turret.Position - guarded.RevivalChamber!.Position).Length() > 30));
    }

    [Fact]
    public void The_layout_is_the_same_every_time()
    {
        IslandLayout first = _planner.For(Here, Field());
        IslandLayout second = _planner.For(Here, Field());

        Assert.Equal(first.Trees, second.Trees);
        Assert.Equal(first.Databanks, second.Databanks);
    }

    [Fact]
    public void Nothing_stands_in_the_way_of_anything_else()
    {
        IslandLayout layout = _planner.For(Here, Field());
        Spot[] spots = [.. layout.Trees, .. layout.MetalDeposits, .. layout.FuelDeposits, .. layout.Chests, .. layout.Databanks];

        Assert.All(spots, spot => Assert.True((spot.Position - layout.RevivalChamber!.Position).Length() > 19));
        Assert.All(spots, spot => Assert.DoesNotContain(
            spots, other => other != spot && (other.Position - spot.Position).Length() < 7));
    }

    [Fact]
    public void A_revival_chamber_stands_on_level_ground()
    {
        IslandLayout layout = _planner.For(Here, Field(height: (x, _) => x < 0 ? -x : 0));

        Assert.True(layout.RevivalChamber!.Position.X > 20);
    }

    [Fact]
    public void Nothing_grows_where_the_map_shows_no_trees()
    {
        Assert.Empty(_planner.For(Here with { Woods = [] }, Field()).Trees);
    }

    /// <summary>A square of 200 by 200 metres.</summary>
    private static IslandSurface Field(Func<float, float, float>? height = null)
    {
        List<Vector3> corners = [];
        for (int x = -100; x < 100; x += 4)
        {
            for (int z = -100; z < 100; z += 4)
            {
                corners.AddRange([At(x, z), At(x, z + 4), At(x + 4, z + 4), At(x, z), At(x + 4, z + 4), At(x + 4, z)]);
            }
        }

        return new IslandSurface(corners, [new Vector3(0, 0, 0)]);

        Vector3 At(float x, float z) => new(x, height?.Invoke(x, z) ?? 0, z);
    }
}
