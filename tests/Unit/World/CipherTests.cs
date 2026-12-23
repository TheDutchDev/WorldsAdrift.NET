using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Inventories;
using WorldsAdrift.Application.World.Knowing;
using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.Crafting;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Unit.Items;

namespace WorldsAdrift.Unit.World;

public sealed class CipherTests
{
    private static readonly ClientId Client = new(7);
    private static readonly Character Ayla = new(CharacterUid.New(), "Ayla");

    private readonly FakeKnowledgeRepository _knowledge = new();
    private readonly WorldFixture _world;
    private readonly PlayerEntity _player;

    public CipherTests()
    {
        _knowledge.Save(Ayla.Uid, new Knowledge(points: 1000));
        _world = new WorldFixture(new WorldOptions(), _knowledge);
        _world.Inventories.Saved[Ayla.Uid] = [];
        _world.Enter(Client, Ayla);
        _player = _world.SessionOf(Client).Player;
        Buy("Basics");
        Buy("Engines");
    }

    private Schematic Engine => _player.Knowledge.Memory.Schematics.Single(schematic => schematic.Invention is not null);

    [Fact]
    public void An_unwanted_design_becomes_a_cipher_of_its_own_kind()
    {
        Cipher cipher = Assert.Single(Scrap()).Stack.Cipher!;

        Assert.Equal(("engine", Rarity.Common, "power"), (cipher.Group, cipher.Rarity, cipher.MainStat));
        Assert.Equal(3, cipher.Changes["power"]);
    }

    [Fact]
    public void A_bought_slot_opens_in_schematics_of_today_and_tomorrow()
    {
        Assert.Empty(Engine.Ciphers);

        Assert.Equal(SpendingOutcome.Success, Buy("Engine cipher"));
        Buy("Engines");

        Assert.All(
            _player.Knowledge.Memory.Schematics.Where(schematic => schematic.Invention is not null),
            schematic => Assert.Equal([null], schematic.Ciphers));
        Assert.Equal(SpendingOutcome.NodeExhausted, Buy("Engine cipher"));
    }

    [Fact]
    public void A_cipher_changes_what_is_built_until_it_is_destroyed()
    {
        Buy("Engine cipher");
        int before = Engine.Design!.Stats["power"];
        int cipher = Assert.Single(Scrap()).Id;

        Ask(new CipherChange(Engine.Id, Slot: 0, cipher));

        Assert.Equal(before + 3, Engine.Design!.Stats["power"]);
        Assert.True(_player.Inventory.IsEmpty);
        Assert.NotNull(_knowledge.Find(Ayla.Uid)!.Memory.Find(Engine.Id)!.Ciphers[0]);

        Ask(new CipherChange(Engine.Id, Slot: 0, ItemId: null));

        Assert.Equal(before, Engine.Design!.Stats["power"]);
        Assert.True(_player.Inventory.IsEmpty);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Without_a_slot_the_cipher_is_kept_and_the_client_gets_an_answer(int slot)
    {
        int cipher = Assert.Single(Scrap()).Id;
        _world.Drain();

        Ask(new CipherChange(Engine.Id, slot, cipher));

        Assert.NotNull(_player.Inventory.Find(cipher));
        Assert.Equal(["update 2: 1081"], _world.Drain().Distinct());
    }

    private IReadOnlyList<Item> Scrap()
    {
        _player.Inventory.Add(new ItemStack(TestItems.Schematic) { Schematic = Engine with { Id = "other", Ciphers = [] } });
        _world.InventoryProtocol.Scrapped = new ItemReference(_player.Id, _player.Inventory.Items.Single().Id);
        _world.Update(Client, _player.Id, PlayerComponents.InventoryRequest);
        _world.InventoryProtocol.Scrapped = null;
        return _player.Inventory.Items;
    }

    private void Ask(CipherChange change)
    {
        _world.InventoryProtocol.Cipher = change;
        _world.Update(Client, _player.Id, PlayerComponents.InventoryRequest);
        _world.InventoryProtocol.Cipher = null;
    }

    private SpendingOutcome? Buy(string node)
    {
        _world.KnowledgeProtocol.Request = node;
        _world.Update(Client, _player.Id, PlayerComponents.Spending);
        return _world.KnowledgeProtocol.LastOutcome;
    }
}
