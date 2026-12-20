using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Inventories;
using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.Items;

namespace WorldsAdrift.Unit.Items;

public sealed class StartingKitTests
{
    private const string Cosmetics = """
        {
          "Head": { "Id": "hair_dreads" },
          "Body": { "Id": "shirt", "ColorProps": { "PrimaryColor": { "r": 1.0, "g": 0.5, "b": 0.0, "a": 1.0 }, "SecondaryColor": { "a": 0.0 } } },
          "Feet": { "Id": null }
        }
        """;

    [Fact]
    public void A_new_character_wears_the_chosen_clothes_in_the_chosen_colours()
    {
        Inventory inventory = KitWith([]).For(Character(Cosmetics));

        Item shirt = Assert.Single(inventory.Items);
        Assert.True(shirt.IsWorn);
        Assert.Equal("shirt", shirt.Stack.Type.Id);
        Assert.Equal(new Dictionary<string, string> { ["PrimaryColor"] = "#FF8000" }, shirt.Stack.Properties);
    }

    [Fact]
    public void A_new_character_carries_the_configured_items()
    {
        Inventory inventory = KitWith(new() { ["iron"] = 150, ["torch"] = 1 }).For(Character("{}"));

        Assert.Equal([("iron", 100), ("iron", 50), ("torch", 1)], inventory.Items.Select(item => (item.Stack.Type.Id, item.Stack.Amount)));
    }

    [Fact]
    public void An_unknown_starting_item_is_reported()
    {
        var problem = Assert.Throws<InvalidOperationException>(() => KitWith(new() { ["unobtainium"] = 1 }).For(Character("{}")));

        Assert.Contains("unobtainium", problem.Message);
    }

    private static StartingKit KitWith(Dictionary<string, int> items) => new(new FakeItemCatalog(), new WorldOptions { StartingItems = items });

    private static Character Character(string cosmetics) => new(CharacterUid.New(), details: new CharacterDetails(
        "Ayla", "local", new CharacterAppearance(cosmetics, "{}"), IsMale: true, SeenIntro: true, SkippedTutorial: true));
}
