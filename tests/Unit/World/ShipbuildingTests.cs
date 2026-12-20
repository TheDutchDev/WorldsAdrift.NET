using System.Numerics;
using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Crafting;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Placing;
using WorldsAdrift.Application.World.Resources;
using WorldsAdrift.Application.World.Shipbuilding;
using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.Ships;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Ships;
using WorldsAdrift.Unit.Items;
using WorldsAdrift.Unit.Ships;

namespace WorldsAdrift.Unit.World;

public sealed class ShipbuildingTests
{
    private const int Yard = 100;
    private const int Iron = 101;
    private const int Oak = 102;

    private static readonly ClientId Client = new(7);
    private static readonly WorldPosition Spot = new(10, 5, 20);
    private static readonly Hull Wide = new HullDrawing().Add(0, 0, 4).ToHull();
    private static readonly LocalPlace OnDeck = new(new Vector3(0, 1, 0), Quaternion.Identity);

    private readonly WorldFixture _world = new(new WorldOptions { IslandPrefab = "island" });

    public ShipbuildingTests()
    {
        _world.Inventories.Saved[Ayla.Uid] =
        [
            new Item(Yard, new ItemStack(TestItems.Shipyard), new GridPosition(0, 4), HotBarSlot: 4),
            new Item(Iron, new ItemStack(TestItems.Iron, 100), new GridPosition(5, 4)),
            new Item(Oak, new ItemStack(TestItems.Oak, 100), new GridPosition(0, 10)),
        ];
        _world.Enter(Client, Ayla);
        _world.HotBarProtocol.SelectedSlot = 4;
        Update(PlayerComponents.Interaction);
        _world.HotBarProtocol.SelectedSlot = null;
        _world.PlacingProtocol.Request = new PlaceRequest(Yard, Spot, Quaternion.Identity);
        Update(PlayerComponents.Placing);
        _world.Events.Publish(new PrefabLoaded(Client, Shipyard.Prefab));
        Use(Shipyard.Id);
    }

    private Character Ayla { get; } = new(CharacterUid.New(), "Ayla");

    private ShipyardEntity Shipyard => (ShipyardEntity)Only("ShipyardOnGround");

    private ShipEntity Ship => (ShipEntity)Only("ShipFrame");

    private PlayerEntity Player => (PlayerEntity)Only("Traveller");

    [Fact]
    public void The_one_who_places_a_shipyard_may_use_it()
    {
        Assert.True(Shipyard.IsMember(Player));
        Assert.Equal([Ayla.Uid], Assert.Single(_world.Placed.Saved).Members);
    }

    [Fact]
    public void Choosing_a_hull_shows_it_and_asks_for_its_materials()
    {
        Assert.True(Ask((player, shipyard) => shipyard.Load(player, slot: 1)));

        Assert.Equal("Boat", Shipyard.Workbench!.Schematic!.Title);
        Assert.False(Shipyard.Draft!.IsModified);

        Assert.True(Ask((player, shipyard) => shipyard.Unload(player)));
        Assert.Null(Shipyard.Draft);
        Assert.False(Ask((player, shipyard) => shipyard.Load(player, slot: 9)));
    }

    [Fact]
    public void A_redrawn_hull_is_kept_once_it_is_saved()
    {
        Ask((player, shipyard) => shipyard.Load(player, slot: 0));
        Assert.True(Ask((player, shipyard) => shipyard.BeginEditing(player)));
        Assert.True(Ask((player, shipyard) => shipyard.Redraw(player, Wide)));
        Assert.True(Shipyard.Draft!.IsModified);
        Assert.Empty(_world.HullDesigns.Saved);

        Assert.True(Ask((player, shipyard) => shipyard.StopEditing(player)));
        Assert.True(Ask((player, shipyard) => shipyard.Save(player, slot: 0)));

        Assert.Equal(Wide, _world.HullDesigns.Saved[Ayla.Uid].Slots[0].Hull);
        Assert.False(Shipyard.Draft!.IsModified);
    }

    [Fact]
    public void Hulls_can_be_renamed()
    {
        _world.ShipyardProtocol.Renaming = new HullRenaming(Slot: 0, "Ark", Number: 1);
        Update(PlayerComponents.HullRequest);

        Assert.Equal("Ark", _world.HullDesigns.Saved[Ayla.Uid].Slots[0].Name);
        Assert.True(Assert.Single(_world.ShipyardProtocol.Answers));
    }

    [Fact]
    public void A_built_frame_hangs_in_the_shipyard_with_its_decks()
    {
        Build();

        Assert.Same(Shipyard, Ship.Dock);
        Assert.Same(Ship, Shipyard.DockedShip);
        Assert.Equal(Ship.Frame.Hull.Decks.Count, Ship.Parts.Count);
        Assert.All(Ship.Parts, deck => Assert.Equal("oak", Assert.Single(deck.Part.Materials).Type.Id));
        Assert.Contains(Ship.Id, _world.Physics.Standing);
        Assert.Equal(Spot.Y + 3, Ship.Position.Y + Ship.Frame.Hull.Lowest.Y, tolerance: 0.01);
        Assert.False(Ask((player, shipyard) => shipyard.Load(player, slot: 1)));
    }

    [Fact]
    public void A_part_can_be_put_on_a_deck_and_taken_off_again()
    {
        Build();
        ShipPartEntity helm = DeliverHelm();
        Assert.Contains(helm.Id, _world.Physics.Falling);
        ShipPartEntity deck = Ship.Parts[0];

        Lift(helm);
        Assert.Same(helm, Player.Lifting);
        Put(new AttachRequest(deck.Id, OnDeck, OnDeck, []));

        Assert.Null(Player.Lifting);
        Assert.Same(deck, helm.Attachment!.Parent);
        Assert.Contains(helm, Ship.Parts);
        Assert.DoesNotContain(helm.Id, _world.Physics.Falling);
        Assert.Equal(Ship.Position + OnDeck.Position, helm.Position);
        Assert.False(deck.CanBeMoved);

        Lift(helm);
        Drop(Spot);

        Assert.Null(helm.Attachment);
        Assert.Equal(Spot, helm.Position);
        Assert.Contains(helm.Id, _world.Physics.Falling);
        Assert.True(deck.CanBeMoved);
    }

    [Fact]
    public void Parts_far_from_a_shipyard_stay_where_they_are()
    {
        Build();
        ShipPartEntity helm = DeliverHelm();
        Lift(helm);

        Drop(Spot + new Vector3(100, 0, 0));
        Assert.NotEqual(Spot.X + 100, helm.Position.X);

        Lift(helm);
        Drop(Spot + new Vector3(30, 0, 0));
        Assert.Equal(Spot.X + 30, helm.Position.X);
    }

    [Fact]
    public void Someone_who_leaves_lets_go_of_the_part()
    {
        Build();
        ShipPartEntity helm = DeliverHelm();
        Lift(helm);

        _world.Events.Publish(new ClientDisconnected(Client));

        Assert.Null(helm.Carrier);
    }

    [Fact]
    public void Ships_are_still_there_after_a_restart()
    {
        Build();
        ShipPartEntity helm = DeliverHelm();
        Lift(helm);
        Put(new AttachRequest(Ship.Parts[0].Id, OnDeck, OnDeck, []));
        DeliverHelm();

        WorldFixture restarted = new(new WorldOptions { IslandPrefab = "island" });
        restarted.Placed.Saved = _world.Placed.Saved;
        restarted.Ships.Saved = _world.Ships.Saved;
        restarted.Events.Publish(new WorldStarted());

        var ship = (ShipEntity)restarted.Find(Assert.Single(restarted.EntitiesOf("ShipFrame")));
        Assert.NotNull(ship.Dock);
        Assert.Equal(Ship.Position, ship.Position);
        Assert.Equal(Ship.Parts.Count, ship.Parts.Count);
        ShipPartEntity restored = Assert.Single(ship.Parts, part => part.Type.Id == "helm");
        Assert.Equal("deck", ((ShipPartEntity)restored.Attachment!.Parent).Type.Id);
        Assert.Equal(2, restarted.EntitiesOf("HelmPrefab").Count);
    }

    [Fact]
    public void Only_a_bare_frame_can_be_taken_apart()
    {
        Build();
        int iron = Ship.Frame.Materials.Sum(material => material.Amount);
        ShipPartEntity helm = DeliverHelm();
        Lift(helm);
        Put(new AttachRequest(Ship.Parts[0].Id, OnDeck, OnDeck, []));

        Reclaim();
        Assert.Single(_world.EntitiesOf("ShipFrame"));

        Lift(helm);
        Drop(Spot);
        int before = CountIron();
        Reclaim();

        Assert.Empty(_world.EntitiesOf("ShipFrame"));
        Assert.Empty(_world.EntitiesOf("DeckPrefab"));
        Assert.Null(Shipyard.DockedShip);
        Assert.Equal(before + iron, CountIron());
    }

    [Fact]
    public void A_salvaged_deck_is_no_longer_part_of_the_ship()
    {
        Build();
        ShipPartEntity deck = Ship.Parts[0];
        int count = Ship.Parts.Count;

        _world.SalvagerProtocol.Shots.Add(new SalvagerShot(deck.Id, deck.Position));
        Update(PlayerComponents.Salvager);

        Assert.Equal(count - 1, Ship.Parts.Count);
        Assert.Equal(count - 1, Assert.Single(_world.Ships.Saved.Ships).Parts.Count);
    }

    private int CountIron() => _world.PlayerInventory.Items.Where(item => item.Stack.Type.Id == "iron").Sum(item => item.Stack.Amount);

    private void Build()
    {
        Ask((player, shipyard) => shipyard.Load(player, slot: 0));
        Craft(workbench => workbench.AddMaterial(Iron, slot: 0));
        Craft(workbench => workbench.AddMaterial(Oak, slot: 1));
        Craft(workbench => workbench.Start());
        _world.Events.Publish((CraftingDue)Assert.Single(_world.Queue.Delayed).Event);
        Show("ShipFrame", "DeckPrefab");
    }

    private ShipPartEntity DeliverHelm()
    {
        ShipPartType type = new FakeShipPartCatalog().Find("helm")!;
        _world.Events.Publish(new ProductBuilt(Shipyard, new Domain.Crafting.ShipPartProduct(type), Design: null, [new ItemStack(TestItems.Iron, 10)]));
        Show("HelmPrefab");
        return (ShipPartEntity)_world.Find(_world.EntitiesOf("HelmPrefab")[^1]);
    }

    private void Show(params string[] prefabs)
    {
        foreach (string prefab in prefabs)
        {
            _world.Events.Publish(new PrefabLoaded(Client, new Prefab(prefab)));
        }
    }

    private bool Ask(HullChange change)
    {
        _world.ShipyardProtocol.Request = new HullRequest(Shipyard.Id, Number: 1, change);
        Update(PlayerComponents.HullRequest);
        _world.ShipyardProtocol.Request = null;
        return _world.ShipyardProtocol.Answers[^1];
    }

    private void Craft(Func<Domain.Crafting.Workbench, bool> change)
    {
        _world.CraftingProtocol.Request = new WorkbenchRequest(Shipyard.Id, workbench => change(workbench));
        Update(PlayerComponents.CraftingRequest);
    }

    private void Lift(ShipPartEntity part)
    {
        _world.LiftToolProtocol.Lifted = part.Id;
        Update(PlayerComponents.Lifting);
    }

    private void Put(AttachRequest request)
    {
        _world.LiftToolProtocol.Attached = request;
        Update(PlayerComponents.Building);
        _world.LiftToolProtocol.Attached = null;
    }

    private void Drop(WorldPosition position)
    {
        _world.LiftToolProtocol.Dropped = new DropRequest(position, Quaternion.Identity);
        Update(PlayerComponents.Building);
        _world.LiftToolProtocol.Dropped = null;
    }

    private void Reclaim()
    {
        _world.InteractionProtocol.Reclaimed = Shipyard.Id;
        Update(PlayerComponents.Interaction);
        _world.InteractionProtocol.Reclaimed = null;
    }

    private void Use(EntityId target)
    {
        _world.InteractionProtocol.Used = target;
        Update(PlayerComponents.Interaction);
        _world.InteractionProtocol.Used = null;
    }

    private void Update(ComponentId component) => _world.Update(Client, Player.Id, component);

    private WorldEntity Only(string prefab) => _world.Find(Assert.Single(_world.EntitiesOf(prefab)));
}
