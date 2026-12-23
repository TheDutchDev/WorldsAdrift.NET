using System.Numerics;
using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Shipbuilding;
using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.Ships;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Placed;
using WorldsAdrift.Domain.World.Ships;
using WorldsAdrift.Unit.Items;
using WorldsAdrift.Unit.Ships;

namespace WorldsAdrift.Unit.World;

public sealed class BlueprintTests
{
    private const int Iron = 100;

    private static readonly ClientId Client = new(7);
    private static readonly FakeShipPartCatalog Parts = new();
    private static readonly Hull Wide = new HullDrawing().Add(0, 0, 4).ToHull();
    private static readonly LocalPlace Middle = new(Vector3.Zero, Quaternion.Identity);
    private static readonly LocalPlace OnDeck = new(new Vector3(0, 1, 0), Quaternion.Identity);
    private static readonly PlacedItem Yard = new(new ItemStack(TestItems.Shipyard), new WorldPosition(10, 5, 20), Quaternion.Identity, []);

    private readonly Character _ayla = new(CharacterUid.New(), "Ayla");
    private readonly WorldFixture _world = new(new WorldOptions());

    public BlueprintTests()
    {
        _world.Placed.Saved = [Yard];
        _world.Ships.Saved = new StoredShips(
            [
                new StoredShip(
                    new ShipFrame("Boat", Wide, [new ItemStack(TestItems.Iron, 10)]),
                    new ShipyardEntity(new EntityId(1), Yard).BerthOf(Wide),
                    Quaternion.Identity,
                    [
                        new StoredAttachment(Part("deck") with { Corners = [Vector3.Zero, Vector3.UnitX, Vector3.UnitZ] }, Parent: null, Middle, Middle),
                        new StoredAttachment(Part("reviver"), Parent: 0, OnDeck, OnDeck),
                        new StoredAttachment(Part("helm") with { Damage = 5 }, Parent: 1, Middle, OnDeck),
                    ]),
            ],
            []);
        _world.Knowledge.Save(_ayla.Uid, new Knowledge(memory: new SchematicMemory(schematics: new FakeSchematicCatalog(Parts).Schematics)));
        _world.Inventories.Saved[_ayla.Uid] = [new Item(Iron, new ItemStack(TestItems.Iron, 40), new GridPosition(0, 5))];
        _world.Events.Publish(new WorldStarted());
        _world.Enter(Client, _ayla);
        Open(_world);
        Assert.Equal(Player, Shipyard.User);
    }

    [Fact]
    public void A_docked_ship_can_be_saved()
    {
        Assert.Null(Ask((office, session) => office.Save(session, Shipyard.Id, " Boat ")));
        Assert.Equal(["Boat"], _world.BlueprintProtocol.LastNames);
        Assert.NotNull(Ask((office, session) => office.Save(session, Shipyard.Id, "Boat")));

        Assert.Null(Ask((office, session) => office.Rename(session, "Boat", "Ship")));
        Assert.Equal(["Ship"], _world.BlueprintProtocol.LastNames);

        Assert.Null(Ask((office, session) => office.Delete(session, "Ship")));
        Assert.Empty(_world.BlueprintProtocol.LastNames);
    }

    [Fact]
    public void While_a_ship_is_docked_no_blueprint_can_be_chosen()
    {
        Ask((office, session) => office.Save(session, Shipyard.Id, "Boat"));

        Assert.NotNull(Ask((office, session) => office.Choose(session, Shipyard.Id, "Boat")));
        Assert.Null(Shipyard.Order);
    }

    /// <summary>Nobody knows how to build the reviver. What stood on it comes to stand on the frame.</summary>
    [Fact]
    public void A_ship_can_be_built_again_without_some_of_its_parts()
    {
        SaveAndChoose();
        Assert.Equal([1, 1, 1, 1], Order.Lines.Select(line => line.Count));
        Assert.Equal(BlueprintFault.UnknownSchematic, Order.Lines[2].Fault);

        Change((order, _) => order.SetEnabled(2, isEnabled: false));
        Assert.NotNull(Ask((office, session) => office.Start(session, Shipyard.Id)));

        Change((order, inventory) => order.AutoFill(inventory));
        Assert.Equal(40 - 10 - 1 - 1, _world.PlayerInventory.Find(Iron)!.Stack.Amount); // The frame, the deck and the helm.
        Assert.Null(Ask((office, session) => office.Start(session, Shipyard.Id)));
        _world.Queue.RunAll<BlueprintDue>(_world.Events);

        ShipEntity ship = Assert.Single(_world.Find<ShipEntity>());
        Assert.Same(Shipyard, ship.Dock);
        Assert.Null(Shipyard.Order);
        ShipPartEntity helm = ship.Parts.Single(part => part.Type.Id == "helm");
        Assert.Equal(2, ship.Parts.Count);
        Assert.Equal(0, helm.Condition.Damage);
        Assert.Same(ship, helm.Attachment!.Parent);
    }

    [Fact]
    public void The_frame_and_its_decks_cannot_be_left_out()
    {
        SaveAndChoose();

        Assert.NotNull(Change((order, _) => order.SetEnabled(0, isEnabled: false)));
        Assert.NotNull(Change((order, _) => order.SetEnabled(1, isEnabled: false)));
    }

    [Fact]
    public void Materials_survive_a_restart()
    {
        SaveAndChoose();
        Change((order, inventory) => order.Add(Iron, 0, 0, inventory));
        Assert.Equal(30, _world.PlayerInventory.Find(Iron)!.Stack.Amount);

        WorldFixture next = new(new WorldOptions());
        next.Placed.Saved = _world.Placed.Saved;
        next.Events.Publish(new WorldStarted());
        Assert.Null(next.Find<ShipyardEntity>().Single().Yield);
        next.Inventories.Saved[_ayla.Uid] = [];
        next.Enter(Client, _ayla);
        Open(next);

        Assert.Equal(10, next.PlayerInventory.Items.Where(item => item.Stack.Type == TestItems.Iron).Sum(item => item.Stack.Amount));
        Assert.Empty(next.Placed.Saved.Single().Contents);
    }

    private ShipyardEntity Shipyard => _world.Find<ShipyardEntity>().Single();

    private PlayerEntity Player => _world.SessionOf(Client).Player;

    private BlueprintOrder Order => Shipyard.Order!;

    private static ShipPart Part(string id) => new(Parts.Find(id)!, Design: null, [new ItemStack(TestItems.Iron)]);

    private static void Open(WorldFixture world)
    {
        world.Events.Publish(new PrefabLoaded(Client, new Prefab("ShipyardOnGround")));
        world.InteractionProtocol.Used = world.Find<ShipyardEntity>().Single().Id;
        world.Update(Client, world.SessionOf(Client).Player.Id, PlayerComponents.Interaction);
        world.InteractionProtocol.Used = null;
    }

    private void SaveAndChoose()
    {
        Ask((office, session) => office.Save(session, Shipyard.Id, "Boat"));
        _world.Shipwright.Dismantle(_world.Find<ShipEntity>().Single());
        Assert.Null(Ask((office, session) => office.Choose(session, Shipyard.Id, "Boat")));
    }

    private string? Change(Func<BlueprintOrder, Inventory, bool> change) =>
        Ask((office, session) => office.Change(session, Shipyard.Id, change));

    private string? Ask(BlueprintRequest request)
    {
        _world.BlueprintProtocol.Request = request;
        _world.Update(Client, Player.Id, PlayerComponents.BlueprintRequest);
        return _world.BlueprintProtocol.LastProblem;
    }
}
