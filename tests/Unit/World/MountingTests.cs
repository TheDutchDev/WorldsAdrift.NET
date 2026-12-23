using System.Numerics;
using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Placing;
using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.Ships;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Islands;
using WorldsAdrift.Domain.World.Mounted;
using WorldsAdrift.Domain.World.Physics;
using WorldsAdrift.Domain.World.Resources;
using WorldsAdrift.Domain.World.Ships;
using WorldsAdrift.Unit.Items;

namespace WorldsAdrift.Unit.World;

public sealed class MountingTests
{
    private const int Bombs = 100;
    private const int Lifters = 101;

    private static readonly ClientId Client = new(7);
    private static readonly FakeShipPartCatalog Parts = new();
    private static readonly LocalPlace OnTop = new(new Vector3(0, 1, 0), Quaternion.Identity);
    private static readonly WorldPosition Spot = new(10, 5, 0);

    private readonly WorldFixture _world = new(new WorldOptions());

    public MountingTests()
    {
        _world.Layouts.Layout = IslandLayout.Empty with { MetalDeposits = [new MetalDepositSpot("variant", TestItems.Iron.Id, Spot, Quaternion.Identity)] };
        _world.Events.Publish(new WorldStarted());
        Character ayla = new(CharacterUid.New(), "Ayla");
        _world.Inventories.Saved[ayla.Uid] =
        [
            new Item(Bombs, new ItemStack(TestItems.Bomb, 5), new GridPosition(0, 0), HotBarSlot: 4),
            new Item(Lifters, new ItemStack(TestItems.Lifter, 5), new GridPosition(4, 0), HotBarSlot: 5),
        ];
        _world.Enter(Client, ayla);
    }

    private PlayerEntity Player => _world.SessionOf(Client).Player;

    [Fact]
    public void A_bomb_explodes_after_a_while_and_harms_what_it_is_stuck_to()
    {
        ShipPartEntity part = LoosePart();

        Place(Bombs, slot: 4, part);

        BombEntity bomb = Assert.Single(_world.Find<BombEntity>());
        Assert.Equal(part.Position + OnTop.Position, bomb.Position);
        Assert.Equal(4, _world.PlayerInventory.Find(Bombs)!.Stack.Amount);
        Assert.Equal(0, part.Condition.Damage);

        _world.Queue.RunAll<FuseSpent>(_world.Events);

        Assert.True(bomb.IsSpent);
        Assert.True(part.Condition.Damage > 0);

        _world.Queue.RunAll<DebrisDue>(_world.Events);

        Assert.Empty(_world.Find<BombEntity>());
    }

    [Fact]
    public void A_bomb_bursts_a_metal_deposit_at_once()
    {
        MetalDepositEntity deposit = _world.Find<MetalDepositEntity>().First();

        Place(Bombs, slot: 4, deposit);
        _world.Queue.RunAll<FuseSpent>(_world.Events);

        Assert.True(deposit.IsBroken);
        Assert.All(deposit.Pieces, piece => Assert.Contains(piece.Id, _world.Physics.Falling.Keys));
    }

    [Fact]
    public void Lifters_carry_a_loose_part_but_never_more_than_its_weight()
    {
        ShipPartEntity part = LoosePart();
        float weight = part.Body.Mass * 9.81f;

        for (int count = 1; count <= 5; count++)
        {
            Place(Lifters, slot: 5, part);
            LetTimePass();
            Assert.Equal(MathF.Min(count * LifterEntity.Lift, weight), _world.Physics.Pushed[part.Id].Force.Y, tolerance: 0.1f);
        }
    }

    [Fact]
    public void A_lifter_can_be_taken_back_and_then_the_part_falls()
    {
        ShipPartEntity part = LoosePart();
        Place(Lifters, slot: 5, part);
        LetTimePass();
        LifterEntity lifter = Assert.Single(_world.Find<LifterEntity>());

        _world.Events.Publish(new EntityShot(_world.SessionOf(Client), lifter, lifter.Position));
        LetTimePass();

        Assert.Empty(_world.Find<LifterEntity>());
        Assert.Equal(5, _world.PlayerInventory.Items.Where(item => item.Stack.Type == TestItems.Lifter).Sum(item => item.Stack.Amount));
        Assert.Equal(default, _world.Physics.Pushed[part.Id]);
    }

    [Fact]
    public void A_lifter_only_holds_on_to_ship_parts()
    {
        Place(Lifters, slot: 5, parent: null);

        Assert.Empty(_world.Find<LifterEntity>());
        Assert.Equal(5, _world.PlayerInventory.Find(Lifters)!.Stack.Amount);
    }

    [Fact]
    public void What_is_stuck_to_something_is_gone_together_with_it()
    {
        ShipPartEntity part = LoosePart();
        Place(Lifters, slot: 5, part);

        _world.Shipwright.Destroy(part);

        Assert.Empty(_world.Find<LifterEntity>());
    }

    [Fact]
    public void A_rope_pulls_a_loose_part_with_the_strength_of_the_original()
    {
        ShipPartEntity part = LoosePart();
        _world.HandlingProtocol.Rope = new RopePull(part.Id, part.Body.Centre, part.Position + new Vector3(100, 0, 0), Tension: 10_000);

        LetTimePass();

        float strongest = Math.Clamp(part.Body.Mass * 4, 1, 400);
        Assert.Equal(strongest, _world.Physics.Pushed[part.Id].Force.Length(), tolerance: 0.1f);

        _world.HandlingProtocol.Rope = null;
        LetTimePass();

        Assert.Equal(default, _world.Physics.Pushed[part.Id]);
    }

    [Fact]
    public void A_player_shoves_a_loose_part_away_until_it_is_faster_than_the_player()
    {
        ShipPartEntity part = LoosePart();
        _world.Events.Publish(new PrefabLoaded(Client, part.Prefab));
        _world.HandlingProtocol.Shove = new Shove(part.Id, new Vector3(5, 0, 0), Vector3.Zero, new Vector3(3, 0, 0));

        _world.Update(Client, Player.Id, PlayerComponents.Shoving);
        Assert.Equal(new Vector3(5, 0, 0), _world.Physics.Kicked[part.Id]);

        _world.Physics.Kicked.Clear();
        _world.Physics.Moved[part.Id] = _world.Physics.Moved[part.Id] with { Velocity = new Vector3(9, 0, 0) };
        _world.Update(Client, Player.Id, PlayerComponents.Shoving);
        Assert.Equal(Vector3.Zero, _world.Physics.Kicked[part.Id]);
    }

    private ShipPartEntity LoosePart()
    {
        _world.Shipwright.Deliver(new ShipPart(Parts.Find("cannon")!, Design: null, [new ItemStack(TestItems.Iron with { Weight = 10 }, 50)]), Spot, Quaternion.Identity);
        ShipPartEntity part = _world.Find<ShipPartEntity>().Single();
        _world.Physics.Moved[part.Id] = BodyMotion.Still(Spot, Quaternion.Identity);
        return part;
    }

    private void Place(int item, int slot, WorldEntity? parent)
    {
        _world.HotBarProtocol.SelectedSlot = slot;
        _world.Update(Client, Player.Id, PlayerComponents.Interaction);
        _world.HotBarProtocol.SelectedSlot = null;
        _world.PlacingProtocol.Request = new PlaceRequest(item, Spot, Quaternion.Identity, parent?.Id, OnTop);
        _world.Update(Client, Player.Id, PlayerComponents.Placing);
    }

    private void LetTimePass() => _world.Events.Publish(new PhysicsDue(TimeSpan.FromMilliseconds(50), _world.Clock.GetUtcNow()));
}
