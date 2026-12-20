using System.Numerics;
using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Resources;
using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Islands;
using WorldsAdrift.Domain.World.Resources;
using WorldsAdrift.Unit.Items;

namespace WorldsAdrift.Unit.World;

public sealed class GatheringTests
{
    private const string Palm = "palm";
    private static readonly ClientId Client = new(7);
    private static readonly WorldPosition Somewhere = new(1, 2, 3);

    private readonly WorldFixture _world = new(new WorldOptions { IslandPrefab = "island" });
    private readonly Character _character = new(CharacterUid.New());

    [Fact]
    public void A_pod_gives_fuel_three_times_and_falls_out_of_its_cradle()
    {
        EntityId pod = Start(new IslandLayout([], [], [new Spot(Somewhere, Quaternion.Identity)], [], []), "Egg").Single();

        List<int> amounts = [];
        for (int shot = 0; shot < 3; shot++)
        {
            Shoot(pod);
            amounts.Add(Carried(TestItems.Fuel));
        }

        Assert.Equal([8, 16, 25], amounts);
        IReadOnlyList<string> sent = _world.Drain();
        Assert.Contains($"update {pod.Value}: {FakeLodgingProtocol.Loose.Value}", sent);
        Assert.Contains($"remove {pod.Value}", sent);
    }

    [Fact]
    public void A_used_up_deposit_comes_back_later()
    {
        EntityId pod = Start(new IslandLayout([], [], [new Spot(Somewhere, Quaternion.Identity)], [], []), "Egg").Single();
        for (int shot = 0; shot < 3; shot++)
        {
            Shoot(pod);
        }

        _world.Drain();
        (TimeSpan delay, object due) = Assert.Single(_world.Queue.Delayed, delayed => delayed.Event is RegrowthDue);
        _world.Events.Publish((RegrowthDue)due);

        Assert.Equal(TimeSpan.FromMinutes(90), delay);
        Assert.Equal(["remove", "entity", "entity"], _world.Drain().Select(sent => sent.Split(' ')[0]));
        Assert.NotEqual(pod, _world.EntitiesOf("Egg").Single());
    }

    [Fact]
    public void Nothing_is_lost_when_the_inventory_is_full()
    {
        _world.Inventories.Saved[_character.Uid] = FullInventory();
        EntityId pod = Start(new IslandLayout([], [], [new Spot(Somewhere, Quaternion.Identity)], [], []), "Egg").Single();

        for (int shot = 0; shot < 5; shot++)
        {
            Shoot(pod);
        }

        Assert.Equal(0, Carried(TestItems.Fuel));
        Assert.Empty(_world.Drain());
    }

    [Fact]
    public void A_piece_of_metal_can_be_taken_out_of_the_rock()
    {
        IReadOnlyList<EntityId> scraps = Start(WithMetal(), "MetalDepositScrap");

        Shoot(scraps[0]);

        Assert.Equal(5, scraps.Count);
        Assert.Equal(50, Carried(TestItems.Iron));
        Assert.Contains($"remove {scraps[0].Value}", _world.Drain());
    }

    [Fact]
    public void A_rock_bursts_after_enough_shots_and_what_is_left_comes_loose()
    {
        IReadOnlyList<EntityId> scraps = Start(WithMetal(), "MetalDepositScrap");
        EntityId deposit = _world.EntitiesOf("metal_deposit_entity").Single();
        Shoot(scraps[0]);

        for (int shot = 1; shot < MetalDepositEntity.MaxHealth; shot++)
        {
            Shoot(deposit);
        }

        Assert.DoesNotContain(_world.Drain(), sent => sent.EndsWith(": 2102", StringComparison.Ordinal));
        Shoot(deposit);

        IEnumerable<string> released = _world.Drain().Where(sent => sent.EndsWith(": 2102", StringComparison.Ordinal));
        Assert.Equal(5, released.Count());
        Assert.Contains(_world.Queue.Delayed, delayed => delayed.Event is RegrowthDue { Previous: MetalDepositEntity });
    }

    [Fact]
    public void An_atlas_shard_is_picked_up_by_hand()
    {
        EntityId shard = Start(WithMetal(), "MetalDepositAtlas").Single();

        Shoot(shard);
        Assert.Equal(0, Carried(TestItems.AtlasShard));

        _world.InteractionProtocol.Used = shard;
        _world.Update(Client, Player, PlayerComponents.Interaction);

        Assert.Equal(1, Carried(TestItems.AtlasShard));
        Assert.Contains($"remove {shard.Value}", _world.Drain());
    }

    [Fact]
    public void A_tree_is_cut_where_the_player_aims_and_the_top_falls()
    {
        EntityId tree = Start(WithTree(), Palm).Single();
        Shoot(tree);
        Assert.Empty(_world.Drain());

        Cut(tree, section: 2);

        EntityId piece = _world.EntitiesOf(Palm).Except([tree]).Single();
        Assert.Contains($"update {tree.Value}: {FakeTreeProtocol.Sections.Value}", _world.Drain());
        Assert.Equal((0b000011, 0b111100), (SectionsOf(tree), SectionsOf(piece)));
        Assert.Contains(tree, _world.Physics.Standing.Keys);
        Assert.Contains(piece, _world.Physics.Falling.Keys);
        Assert.Contains(_world.Queue.Delayed, delayed => delayed.Event is DebrisDue);
    }

    [Fact]
    public void A_fallen_part_that_is_too_big_to_take_is_cut_again()
    {
        EntityId tree = Start(WithTree(), Palm).Single();
        Cut(tree, section: 1);
        EntityId top = _world.EntitiesOf(Palm).Except([tree]).Single();

        Cut(top, section: 4);

        Assert.Equal(0, Carried(TestItems.Oak));
        Assert.Equal(0b001110, SectionsOf(top));
        Assert.Equal(3, _world.EntitiesOf(Palm).Count);
    }

    [Fact]
    public void A_part_that_is_cut_off_can_be_taken_when_it_is_small_enough()
    {
        EntityId tree = Start(WithTree(), Palm).Single();
        Cut(tree, section: 3);
        EntityId piece = _world.EntitiesOf(Palm).Except([tree]).Single();

        Cut(piece, section: 4);

        Assert.Equal(45, Carried(TestItems.Oak));
        Assert.DoesNotContain(piece, _world.EntitiesOf(Palm));
    }

    [Fact]
    public void A_damaged_tree_grows_again_later_but_only_once()
    {
        EntityId tree = Start(WithTree(), Palm).Single();

        Cut(tree, section: 4);
        Cut(tree, section: 2);

        object due = Assert.Single(_world.Queue.Delayed, delayed => delayed.Event is TreeRegrowthDue).Event;
        _world.Drain();
        _world.Events.Publish((TreeRegrowthDue)due);
        Assert.Equal(0b111111, SectionsOf(tree));
        Assert.Equal([$"update {tree.Value}: {FakeTreeProtocol.Sections.Value}"], _world.Drain());
    }

    private EntityId Player => _world.EntitiesOf("Traveller").Single();

    private static IslandLayout WithMetal() =>
        new([], [new MetalDepositSpot("variant", TestItems.Iron.Id, Somewhere, Quaternion.Identity)], [], [], []);

    private static IslandLayout WithTree() => new([new PrefabSpot(Palm, Somewhere, Quaternion.Identity)], [], [], [], []);

    /// <summary>Returns the entities with the given prefab, after the player has entered and sees everything.</summary>
    private IReadOnlyList<EntityId> Start(IslandLayout layout, string prefab)
    {
        _world.Layouts.Layout = layout;
        _world.Events.Publish(new WorldStarted());
        _world.Enter(Client, _character);
        LoadPrefabs(Client);
        return _world.EntitiesOf(prefab);
    }

    private void LoadPrefabs(ClientId client)
    {
        foreach (string prefab in new[] { "island", "Traveller", "EggHolder", "Egg", "metal_deposit_entity", "MetalDepositScrap", "MetalDepositAtlas", Palm })
        {
            _world.Events.Publish(new PrefabLoaded(client, new Prefab(prefab)));
        }

        _world.Drain();
    }

    private void Cut(EntityId tree, int section)
    {
        _world.SalvagerProtocol.Aim = new TreeAim(tree, section, IsUpperHalf: false);
        _world.Update(Client, Player, PlayerComponents.TreeAim);
        _world.Drain();
        Shoot(tree);
    }

    private void Shoot(EntityId target)
    {
        _world.SalvagerProtocol.Shots.Clear();
        _world.SalvagerProtocol.Shots.Add(new SalvagerShot(target, Somewhere));
        _world.Update(Client, Player, PlayerComponents.Salvager);
    }

    private int SectionsOf(EntityId tree) => ((TreeEntity)_world.Find(tree)).Sections;

    private int Carried(ItemType type) =>
        _world.PlayerInventory.Items.Where(item => item.Stack.Type.Id == type.Id).Sum(item => item.Stack.Amount);

    private static List<Item> FullInventory()
    {
        Inventory inventory = new();
        while (inventory.Add(new ItemStack(TestItems.Shirt)))
        {
        }

        while (inventory.Add(new ItemStack(TestItems.Filler)))
        {
        }

        return [.. inventory.Items];
    }
}
