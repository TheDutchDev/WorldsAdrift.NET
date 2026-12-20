using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.Crafting;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Unit.World;

public sealed class LearningTests
{
    private static readonly ClientId Client = new(7);
    private static readonly EntityId Player = new(2);
    private static readonly Character Ayla = new(CharacterUid.New(), "Ayla");

    private readonly FakeKnowledgeRepository _knowledge = new();
    private readonly WorldFixture _world;

    public LearningTests()
    {
        _knowledge.Save(Ayla.Uid, new Knowledge(points: 100, lifetimePoints: 100));
        _world = new WorldFixture(new WorldOptions { IslandPrefab = "island" }, _knowledge);
        _world.Enter(Client, Ayla);
    }

    private Knowledge Known => ((PlayerEntity)_world.Find(Player)).Knowledge;

    [Fact]
    public void Knowledge_buys_schematics()
    {
        Assert.Equal(SpendingOutcome.Success, Buy("Basics"));

        Assert.Equal(["update 2: 22", "update 2: 21"], _world.Drain());
        Assert.Equal((80, 100), (Known.Points, Known.LifetimePoints));
        Assert.NotNull(Known.Memory.Find("helm"));
        Assert.Equal(1, _knowledge.Find(Ayla.Uid)!.NodeUses["Basics"]);
    }

    [Fact]
    public void A_node_that_teaches_the_same_every_time_can_be_bought_once()
    {
        Buy("Basics");

        Assert.Equal(SpendingOutcome.NodeExhausted, Buy("Basics"));
        Assert.Equal(80, Known.Points);
    }

    [Fact]
    public void A_design_is_different_every_time_and_opens_the_next_node_after_a_few()
    {
        Assert.Equal(SpendingOutcome.NodeLocked, Buy("Engines"));
        Buy("Basics");
        Buy("Engines");
        Buy("Engines");
        Assert.Equal(SpendingOutcome.NodeLocked, Buy("Better engines"));
        Buy("Engines");

        Assert.Equal(SpendingOutcome.Success, Buy("Better engines"));
        Assert.Equal(4, Known.Memory.Schematics.Where(schematic => schematic.Design is not null).DistinctBy(schematic => schematic.Id).Count());
        Assert.Equal(40, Known.Points);
    }

    [Fact]
    public void Remembering_more_gets_more_expensive_up_to_a_limit()
    {
        Buy("Memory");
        Buy("Memory");
        Buy("Memory");

        Assert.Equal(100 - 5 - 15 - 20, Known.Points);
        Assert.Equal(23, Known.Memory.SlotsFor(CraftingPlace.AssemblyStation));
        Assert.Equal(SpendingOutcome.NodeExhausted, Buy("Memory"));
    }

    [Fact]
    public void A_full_memory_costs_nothing()
    {
        Known.Memory.AddSlots(-20);

        Assert.Equal(SpendingOutcome.MemoryFull, Buy("Basics"));
        Assert.Equal(100, Known.Points);
    }

    [Fact]
    public void Unknown_nodes_and_empty_pockets_are_refused()
    {
        Assert.Equal(SpendingOutcome.UnknownNode, Buy("Magic"));
        Buy("Basics");
        for (int bought = 0; bought < 8; bought++)
        {
            Buy("Engines");
        }

        Assert.Equal(SpendingOutcome.NotEnoughKnowledge, Buy("Engines"));
    }

    [Fact]
    public void A_schematic_can_be_forgotten()
    {
        Buy("Basics");
        _world.Drain();

        _world.KnowledgeProtocol.Request = "helm";
        _world.Update(Client, Player, PlayerComponents.Forgetting);

        Assert.Equal(["update 2: 22"], _world.Drain());
        Assert.Empty(_knowledge.Find(Ayla.Uid)!.Memory.Schematics);
    }

    private SpendingOutcome? Buy(string node)
    {
        _world.KnowledgeProtocol.Request = node;
        _world.Update(Client, Player, PlayerComponents.Spending);
        return _world.KnowledgeProtocol.LastOutcome;
    }
}
