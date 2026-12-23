using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Questing;
using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.Crafting;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.Ships;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Unit.Items;

namespace WorldsAdrift.Unit.World;

public sealed class TutorialTests
{
    private static readonly ClientId Client = new(7);
    private static readonly Character Ayla = new(CharacterUid.New(), "Ayla");
    private static readonly Schematic ScannerSchematic = new(
        ItemType.Scanner, "Scanner Tool", "utility", TimeSpan.FromSeconds(10), new ItemProduct(new ItemStack(TestItems.Scanner)),
        [new Requirement("Casing", "Metal", 100, "iron")]);

    private readonly Tutorial _tutorial = new(
        new FakeItemCatalog { Types = [TestItems.Scanner] },
        new FakeSchematicCatalog(new FakeShipPartCatalog()) { Schematics = [ScannerSchematic] });

    [Fact]
    public void New_players_can_craft_a_scanner()
    {
        Assert.Equal([ScannerSchematic], _tutorial.FirstKnowledge().Memory.Schematics);
    }

    [Fact]
    public void Players_who_left_the_first_island_are_done_with_its_quests()
    {
        PlayerEntity player = NewPlayer();
        player.Quests = new QuestLog([new QuestProgress(100, 1), new QuestProgress(130, 0)], [120, 104]);

        _tutorial.Conclude(player);

        Assert.Equal([new QuestProgress(130, 0)], player.Quests.Running);
        Assert.Equal([100, 101, 104, 105, 120], player.Quests.Completed.Order());
        Assert.NotNull(player.Inventory.Scanner);
        Assert.Empty(player.Knowledge.Memory.Schematics);
    }

    [Fact]
    public void Nobody_gets_a_second_scanner()
    {
        PlayerEntity player = NewPlayer();

        _tutorial.Conclude(player);
        _tutorial.Conclude(player);

        Assert.Single(player.Inventory.Items);
    }

    [Theory]
    [InlineData(101, 2, 2)]
    [InlineData(101, 4, 2)]
    [InlineData(101, 7, 6)]
    [InlineData(110, 3, 1)]
    [InlineData(111, 3, 3)]
    public void Steps_in_a_window_begin_again_with_opening_it(int quest, int left, int resumed)
    {
        QuestLog quests = Tutorial.Resume(new QuestLog([new QuestProgress(quest, left)], [100]));

        Assert.Equal([new QuestProgress(quest, resumed)], quests.Running);
        Assert.Equal([100], quests.Completed);
    }

    [Fact]
    public void Hints_that_were_shown_are_remembered()
    {
        WorldFixture world = new(new WorldOptions());
        world.Enter(Client, Ayla);
        world.NoteProtocol.Notes["hints"] = "3";
        world.Update(Client, world.SessionOf(Client).Player.Id, PlayerComponents.Notes);
        world.Events.Publish(new ClientDisconnected(Client));

        world.Enter(Client, Ayla);

        Assert.Equal("3", world.SessionOf(Client).Player.Notes["hints"]);
    }

    private PlayerEntity NewPlayer() =>
        new(new EntityId(1), Ayla, WorldPosition.Origin, new Inventory(), _tutorial.FirstKnowledge(), new HullDesigns([]));
}
