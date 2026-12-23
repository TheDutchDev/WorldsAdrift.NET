using System.Numerics;
using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.Ships;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Placed;
using WorldsAdrift.Domain.World.Ships;
using WorldsAdrift.Unit.Items;
using WorldsAdrift.Unit.Ships;

namespace WorldsAdrift.Unit.World;

public sealed class ShipLessonsTests
{
    private const int LearnShipbuilding = 110;
    private const int BuildShip = 111;

    private static readonly ClientId Client = new(7);
    private static readonly Character Ayla = new(CharacterUid.New(), "Ayla");
    private static readonly FakeShipPartCatalog Parts = new();
    private static readonly LocalPlace Middle = new(Vector3.Zero, Quaternion.Identity);
    private static readonly Hull Wide = new HullDrawing().Add(0, 0, 4).ToHull();
    private static readonly PlacedItem Yard =
        new(new ItemStack(TestItems.Shipyard), new WorldPosition(10, 5, 20), Quaternion.Identity, Contents: []) { Members = [Ayla.Uid] };

    private readonly WorldFixture _world = new(new WorldOptions());

    [Fact]
    public void Someone_who_has_a_ship_that_can_fly_needs_no_lessons()
    {
        Build("reviver", "core", "helm", "sail");

        QuestLog quests = Enter(knowsShipbuilding: true, new QuestProgress(LearnShipbuilding, 0));

        Assert.Empty(quests.Running);
        Assert.Contains(LearnShipbuilding, quests.Completed);
        Assert.Contains(BuildShip, quests.Completed);
    }

    [Theory]
    [InlineData(8, "deck")]
    [InlineData(11, "reviver", "core", "helm")]
    [InlineData(4)]
    public void Lessons_go_on_with_what_the_ship_does_not_have(int step, params string[] parts)
    {
        Build(parts);

        Assert.Equal([new QuestProgress(BuildShip, step)], Enter(knowsShipbuilding: true, new QuestProgress(LearnShipbuilding, 0)).Running);
    }

    [Fact]
    public void A_shipyard_does_not_have_to_be_built_twice()
    {
        _world.Placed.Saved = [Yard];
        _world.Events.Publish(new WorldStarted());

        Assert.Equal([new QuestProgress(BuildShip, 3)], Enter(knowsShipbuilding: true, new QuestProgress(BuildShip, 1)).Running);
    }

    [Fact]
    public void Lessons_never_go_back()
    {
        Assert.Equal([new QuestProgress(BuildShip, 2)], Enter(knowsShipbuilding: true, new QuestProgress(BuildShip, 2)).Running);
    }

    [Theory]
    [InlineData(24, 0)]
    [InlineData(25, 1)]
    public void Enough_knowledge_is_as_much_as_shipbuilding_costs(int points, int step)
    {
        QuestLog quests = Enter(knowsShipbuilding: false, new QuestProgress(LearnShipbuilding, 0), points);

        Assert.Equal([new QuestProgress(LearnShipbuilding, step)], quests.Running);
    }

    [Fact]
    public void Learning_shipbuilding_without_following_the_lesson_ends_it()
    {
        Enter(knowsShipbuilding: false, new QuestProgress(LearnShipbuilding, 0), points: 25);

        Learn();

        Assert.Equal([LearnShipbuilding], _world.QuestProtocol.Finished);
        Assert.Equal([new QuestProgress(BuildShip, 0)], _world.QuestProtocol.Begun);
    }

    [Fact]
    public void The_client_ends_the_last_step_itself()
    {
        Enter(knowsShipbuilding: false, new QuestProgress(LearnShipbuilding, 0), points: 25);
        PlayerEntity player = _world.SessionOf(Client).Player;
        player.Quests = player.Quests with { Running = [new QuestProgress(LearnShipbuilding, 3)] };

        Learn();

        Assert.Empty(_world.QuestProtocol.Finished);
        Assert.Empty(_world.QuestProtocol.Begun);
    }

    private void Build(params string[] parts)
    {
        _world.Placed.Saved = [Yard];
        _world.Ships.Saved = new StoredShips(
            [
                new StoredShip(
                    new ShipFrame("Boat", Wide, [new ItemStack(TestItems.Iron, 10)]),
                    new ShipyardEntity(new EntityId(1), Yard).BerthOf(Wide),
                    Quaternion.Identity,
                    [.. parts.Select(Stored)]),
            ],
            []);
        _world.Events.Publish(new WorldStarted());
    }

    private static StoredAttachment Stored(string type) => new(
        new ShipPart(Parts.Find(type)!, Design: null, [new ItemStack(TestItems.Iron)]) { Owner = type == "reviver" ? new Registration(Ayla.Uid, "Ayla") : null },
        Parent: null,
        Middle,
        Middle);

    private void Learn()
    {
        _world.KnowledgeProtocol.Request = "Shipbuilding";
        _world.Update(Client, _world.SessionOf(Client).Player.Id, PlayerComponents.Spending);
    }

    private QuestLog Enter(bool knowsShipbuilding, QuestProgress progress, int points = 0)
    {
        _world.Knowledge.Save(Ayla.Uid, new Knowledge(points, nodeUses: knowsShipbuilding ? new Dictionary<string, int> { ["Shipbuilding"] = 1 } : null));
        _world.Quests.Save(Ayla.Uid, new QuestLog([progress], [100, 101, 104, 105]));
        _world.Enter(Client, Ayla);
        return _world.SessionOf(Client).Player.Quests;
    }
}
