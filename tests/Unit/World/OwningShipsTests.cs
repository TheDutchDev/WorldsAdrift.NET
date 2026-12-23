using System.Numerics;
using WorldsAdrift.Application.Characters;
using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Moving;
using WorldsAdrift.Application.World.Surviving;
using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.Ships;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Ships;
using WorldsAdrift.Unit.Items;
using WorldsAdrift.Unit.Ships;

namespace WorldsAdrift.Unit.World;

public sealed class OwningShipsTests
{
    private static readonly ClientId First = new(7);
    private static readonly ClientId Second = new(8);
    private static readonly FakeShipPartCatalog Parts = new();
    private static readonly WorldPosition Sky = new(0, 200, 0);
    private static readonly LocalPlace Middle = new(Vector3.Zero, Quaternion.Identity);
    private static readonly Hull Wide = new HullDrawing().Add(0, 0, 4).ToHull();

    private readonly Character _ayla = new(CharacterUid.New(), "Ayla");
    private readonly Character _bram = new(CharacterUid.New(), "Bram");

    private WorldFixture _world = new(new WorldOptions());

    [Fact]
    public void A_ship_belongs_to_who_is_registered_on_it()
    {
        Begin();
        Assert.False(Ship.IsOwned);

        Use(First, Reviver);

        Assert.True(Ship.IsOwnedBy(_ayla.Uid));
        Assert.False(Ship.IsOwnedBy(_bram.Uid));
        Assert.Equal(_ayla.Uid, StoredReviver.Owner?.Character);
    }

    [Fact]
    public void A_reviver_has_one_owner()
    {
        Begin();
        Use(First, Reviver);

        Use(Second, Reviver);

        Assert.False(Ship.IsOwnedBy(_ayla.Uid));
        Assert.True(Ship.IsOwnedBy(_bram.Uid));
    }

    [Fact]
    public void Storage_is_locked_for_others_until_it_breaks()
    {
        Begin();
        Use(First, Reviver);

        Use(Second, Storage);
        Assert.Null(Storage.User);

        _world.DamageControl.Harm(Storage, (int)(Storage.Condition.Most * 0.9f));
        Use(Second, Storage);
        Assert.Equal(_world.SessionOf(Second).Player, Storage.User);
    }

    [Fact]
    public void An_owner_opens_the_storage()
    {
        Begin();
        Use(First, Reviver);

        Use(First, Storage);

        Assert.Equal(_world.SessionOf(First).Player, Storage.User);
    }

    [Theory]
    [InlineData(WarRules.Everywhere, true)]
    [InlineData(WarRules.OnlyInTheBadlands, false)]
    public void In_peaceful_regions_nobody_steers_the_ship_of_another(WarRules rules, bool isAllowed)
    {
        _world = new WorldFixture(new WorldOptions { WarRules = rules });
        Begin();
        Use(First, Reviver);

        Use(Second, Helm);

        Assert.Equal(isAllowed, Helm.User is not null);
    }

    [Fact]
    public void A_ship_leaves_with_its_last_owner_and_comes_back_with_the_first()
    {
        Begin();
        Use(First, Reviver);
        WorldPosition onDeck = Ship.Position + new Vector3(0, 1, 0);
        Stand(First, onDeck);

        _world.Events.Publish(new ClientDisconnected(First));
        Assert.Single(_world.Find<ShipEntity>());
        _world.Queue.RunAll<ShipDepartureDue>(_world.Events);
        Assert.Empty(_world.Find<ShipEntity>());
        Assert.Empty(_world.Find<ShipPartEntity>());
        Assert.Single(_world.Ships.Saved.Ships);

        _world.Physics.IsEverythingBlocked = true;
        _world.Enter(First, _ayla);
        Assert.True(Ship.IsOwnedBy(_ayla.Uid));
        Assert.True((_world.SessionOf(First).Player.Position - onDeck).Length() < 0.01f);
    }

    [Fact]
    public void A_ship_stays_while_one_of_its_owners_does()
    {
        Begin(revivers: 2);
        ReviverEntity[] revivers = [.. _world.Find<ReviverEntity>()];
        Use(First, revivers[0]);
        Use(Second, revivers[1]);

        _world.Events.Publish(new ClientDisconnected(First));
        _world.Queue.RunAll<ShipDepartureDue>(_world.Events);

        Assert.Single(_world.Find<ShipEntity>());
    }

    [Fact]
    public void Owned_ships_wait_for_their_owner_when_the_server_starts()
    {
        _world.Ships.Saved = Stored(part => part.Type.Kind == ShipPartKind.Reviver ? part with { Owner = new Registration(_ayla.Uid, "Ayla") } : part);
        _world.Events.Publish(new WorldStarted());
        Assert.Empty(_world.Find<ShipEntity>());

        _world.Enter(Second, _bram);
        Assert.Empty(_world.Find<ShipEntity>());

        _world.Enter(First, _ayla);
        Assert.Single(_world.Find<ShipEntity>());
    }

    [Fact]
    public void The_ship_of_a_deleted_character_is_free()
    {
        _world.Ships.Saved = Stored(part => part.Type.Kind == ShipPartKind.Reviver ? part with { Owner = new Registration(_ayla.Uid, "Ayla") } : part);
        _world.Events.Publish(new WorldStarted());

        _world.Events.Publish(new CharacterDeleted(_ayla.Uid));
        _world.Queue.RunAll<RegistrationLapsed>(_world.Events);

        Assert.False(Ship.IsOwned);
    }

    [Fact]
    public void The_dead_come_back_on_their_own_ship()
    {
        Begin();
        Use(First, Reviver);
        PlayerEntity player = _world.SessionOf(First).Player;
        Stand(First, new WorldPosition(50, -30, 2));
        Die(First);

        Revive(First, RevivalRequest.ReviveAboard);

        Assert.True(player.Health.IsAlive);
        Assert.Same(Ship, player.Footing?.Ship);
        Assert.True(Ship.Carries(player.Position));
        Assert.True(Ship.IsOwnedBy(_ayla.Uid));

        Revive(First, RevivalRequest.Arrive);
        _world.MovementProtocol.Movement = new Movement(player.Position, null) { IsOnItsOwn = true };
        _world.Update(First, player.Id, PlayerComponents.Movement);
        Assert.Null(player.Footing);
    }

    [Fact]
    public void A_revival_without_charge_damages_the_ship()
    {
        Begin(charge: 0);
        Use(First, Reviver);
        Stand(First, new WorldPosition(9_000, -30, 0));
        Die(First);

        Revive(First, RevivalRequest.ReviveAboard);

        Assert.True(_world.SessionOf(First).Player.Health.IsAlive);
        Assert.All(Ship.Parts, part => Assert.True(part.Condition.Damage > 0));
    }

    [Fact]
    public void Who_comes_back_in_a_chamber_is_no_longer_registered()
    {
        Begin();
        Use(First, Reviver);
        Die(First);

        Revive(First, RevivalRequest.ReviveNearby);

        Assert.False(Ship.IsOwned);
    }

    [Fact]
    public void A_ship_of_nobody_disappears_in_the_end()
    {
        Begin();
        Stand(First, new WorldPosition(500, 0, 0));
        Stand(Second, new WorldPosition(500, 0, 0));

        _world.Events.Publish(new SecondPassed(TimeSpan.FromHours(47)));
        Assert.Single(_world.Find<ShipEntity>());
        _world.Events.Publish(new SecondPassed(TimeSpan.FromHours(2)));
        Assert.Empty(_world.Find<ShipEntity>());
    }

    private ShipEntity Ship => _world.Find<ShipEntity>().Single();

    private ReviverEntity Reviver => _world.Find<ReviverEntity>().First();

    private ShipStorageEntity Storage => _world.Find<ShipStorageEntity>().Single();

    private HelmEntity Helm => _world.Find<HelmEntity>().Single();

    private ShipPart StoredReviver => _world.Ships.Saved.Ships.Single().Parts.Select(part => part.Part).Single(part => part.Type.Kind == ShipPartKind.Reviver);

    private void Begin(int revivers = 1, float charge = 1)
    {
        _world.Ships.Saved = Stored(part => part with { Charge = charge }, revivers);
        _world.Events.Publish(new WorldStarted());
        _world.Enter(First, _ayla);
        _world.Enter(Second, _bram);
        foreach (ClientId client in (ClientId[])[First, Second])
        {
            foreach (string prefab in (string[])["ShipFrame", "HelmPrefab", "ReviverPrefab", "StoragePrefab"])
            {
                _world.Events.Publish(new PrefabLoaded(client, new Prefab(prefab)));
            }
        }
    }

    private static StoredShips Stored(Func<ShipPart, ShipPart> change, int revivers = 1) => new(
        [
            new StoredShip(
                new ShipFrame("Boat", Wide, [new ItemStack(TestItems.Iron, 10)]),
                Sky,
                Quaternion.Identity,
                [
                    .. Enumerable.Repeat("reviver", revivers).Concat(["helm", "storage"]).Select(id => new StoredAttachment(
                        change(new ShipPart(Parts.Find(id)!, Design: null, [new ItemStack(TestItems.Iron)])), Parent: null, Middle, Middle)),
                ]),
        ],
        []);

    private void Use(ClientId client, WorldEntity target)
    {
        _world.InteractionProtocol.Used = target.Id;
        _world.Update(client, _world.SessionOf(client).Player.Id, PlayerComponents.Interaction);
        _world.InteractionProtocol.Used = null;
    }

    private void Stand(ClientId client, WorldPosition place)
    {
        _world.MovementProtocol.Movement = new Movement(place, Rotation: null);
        _world.Update(client, _world.SessionOf(client).Player.Id, PlayerComponents.Movement);
    }

    private void Die(ClientId client)
    {
        _world.HealthProtocol.Damage = 500;
        _world.Update(client, _world.SessionOf(client).Player.Id, PlayerComponents.Impact);
    }

    private void Revive(ClientId client, RevivalRequest request)
    {
        _world.HealthProtocol.Request = request;
        _world.Update(client, _world.SessionOf(client).Player.Id, PlayerComponents.Revival);
    }
}
