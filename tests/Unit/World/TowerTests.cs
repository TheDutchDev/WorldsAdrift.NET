using System.Numerics;
using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Conquering;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Placing;
using WorldsAdrift.Application.World.Resources;
using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Islands;
using WorldsAdrift.Domain.World.Placed;
using WorldsAdrift.Unit.Items;

namespace WorldsAdrift.Unit.World;

public sealed class TowerTests
{
    private const int Tower = 100;
    private const int Spare = 101;
    private const int Slot = 4;

    private static readonly ClientId Client = new(7);
    private static readonly ClientId OtherClient = new(8);
    private static readonly WorldPosition Spot = new(10, 0, 0);

    private readonly WorldFixture _world;

    public TowerTests()
    {
        FakeWorldAtlas atlas = new();
        atlas.Islands[0] = FakeWorldAtlas.IslandAt("island", WorldPosition.Origin, tier: 4);
        atlas.Islands.Add(FakeWorldAtlas.IslandAt("neighbour", new WorldPosition(1500, 0, 0), tier: 4));
        _world = new WorldFixture(new WorldOptions(), atlas: atlas);
        _world.Inventories.Saved[Ayla.Uid] =
        [
            new Item(Tower, new ItemStack(TestItems.Tower), new GridPosition(0, 4), HotBarSlot: Slot),
            new Item(Spare, new ItemStack(TestItems.Tower), new GridPosition(4, 4), HotBarSlot: Slot + 1),
        ];
        _world.Events.Publish(new WorldStarted());
        _world.Enter(Client, Ayla);
        _world.Enter(OtherClient, Bram);
    }

    private Character Ayla { get; } = new(CharacterUid.New(), "Ayla");

    private Character Bram { get; } = new(CharacterUid.New(), "Bram");

    private TowerEntity Built => _world.Find<TowerEntity>().Single();

    [Fact]
    public void Only_a_member_of_an_alliance_can_build_one()
    {
        Place(Tower, Slot);

        Assert.Empty(_world.Find<TowerEntity>());
        Assert.NotNull(_world.SessionOf(Client).Player.Inventory.Find(Tower));
    }

    [Fact]
    public void An_island_can_have_only_one()
    {
        Build();

        Place(Spare, Slot + 1);

        Assert.Equal("The Cardinals", Built.Claim.AllianceName);
        Assert.Same(Built, _world.Find<IslandEntity>().First().Tower);
        Assert.True(_world.Physics.Standing.ContainsKey(Built.Id));
    }

    [Fact]
    public void Most_islands_cannot_be_claimed()
    {
        WorldFixture peaceful = new(new WorldOptions { WarRules = WarRules.OnlyInTheBadlands }, atlas: AtlasOf(tier: 3));
        WorldFixture violent = new(new WorldOptions(), atlas: AtlasOf(tier: 3));
        WorldFixture tame = new(new WorldOptions(), atlas: AtlasOf(tier: 2));
        foreach (WorldFixture world in (WorldFixture[])[peaceful, violent, tame])
        {
            world.Events.Publish(new WorldStarted());
        }

        Assert.False(peaceful.Find<IslandEntity>().Single().IsContested);
        Assert.True(violent.Find<IslandEntity>().Single().IsContested);
        Assert.False(tame.Find<IslandEntity>().Single().IsContested);
    }

    [Fact]
    public void The_alliance_names_it_once()
    {
        Build();

        Ask(Client, new TowerRequest(TowerRequestKind.Rename, "New H4ven"));
        Assert.NotNull(_world.TowerProtocol.Problem);
        Ask(Client, new TowerRequest(TowerRequestKind.Rename, "New Haven"));
        Assert.Null(_world.TowerProtocol.Problem);
        Ask(Client, new TowerRequest(TowerRequestKind.Rename, "Elsewhere"));
        Assert.NotNull(_world.TowerProtocol.Problem);

        Assert.Equal("New Haven", Assert.Single(_world.Placed.Saved).Claim!.Name);
    }

    [Fact]
    public void Others_can_only_see_who_has_how_many_islands()
    {
        Build();

        Ask(OtherClient, new TowerRequest(TowerRequestKind.Rank));
        Assert.Equal(1, _world.TowerProtocol.Ranking["The Cardinals"]);

        Ask(OtherClient, new TowerRequest(TowerRequestKind.Scan));
        Assert.Empty(_world.TowerProtocol.Echoes);
        Ask(OtherClient, new TowerRequest(TowerRequestKind.Schedule, Hour: 3));
        Assert.NotNull(_world.TowerProtocol.Problem);
    }

    [Fact]
    public void The_radar_shows_the_islands_around()
    {
        Build();

        Ask(Client, new TowerRequest(TowerRequestKind.Scan));

        Assert.Equal(2, _world.TowerProtocol.Echoes.Count);
        Assert.Equal("The Cardinals", Assert.Single(_world.TowerProtocol.Echoes[0].Alliances));
        Assert.Empty(_world.TowerProtocol.Echoes[1].Alliances);
        Assert.Equal(1490, _world.TowerProtocol.Echoes[1].Distance.X);
    }

    [Fact]
    public void Everyone_near_it_hears_a_broadcast()
    {
        Build();

        Ask(Client, new TowerRequest(TowerRequestKind.Broadcast, "Leave this island!"));

        Assert.Equal(2, _world.Drain().Count(sent => sent.StartsWith("command", StringComparison.Ordinal)));
    }

    [Fact]
    public void It_is_weak_at_first_and_then_nothing_can_harm_it()
    {
        Build();

        _world.DamageControl.Harm(Built, 10);
        Assert.Equal(50, Built.Condition.Damage);

        Wait(TimeSpan.FromMinutes(31));
        _world.DamageControl.Harm(Built, 10);
        Assert.Equal(50, Built.Condition.Damage);
        Assert.Equal(Vulnerability.Invulnerable, Built.Vulnerability);
    }

    [Fact]
    public void It_falls_over_before_it_can_be_taken_away()
    {
        Build();
        Salvage();
        Assert.Equal(10, Built.Condition.Damage);

        _world.DamageControl.Harm(Built, 370);

        Assert.True(_world.Physics.Falling.ContainsKey(Built.Id));
        Assert.Null(Record.Exception(Salvage));
        Assert.Empty(_world.Find<TowerEntity>());
        Assert.Null(_world.Find<IslandEntity>().First().Tower);
        Assert.Empty(_world.Placed.Saved);
    }

    [Fact]
    public void It_is_still_there_after_a_restart()
    {
        Build();
        Ask(Client, new TowerRequest(TowerRequestKind.Schedule, Hour: 20));
        _world.DamageControl.Harm(Built, 100);

        WorldFixture restarted = new(new WorldOptions(), atlas: AtlasOf(tier: 4));
        restarted.Placed.Saved = _world.Placed.Saved;
        restarted.Events.Publish(new WorldStarted());

        TowerEntity tower = restarted.Find<TowerEntity>().Single();
        Assert.Equal(20, tower.Claim.VulnerableFrom);
        Assert.Equal(500, tower.Condition.Damage);
        Assert.Same(tower, restarted.Find<IslandEntity>().Single().Tower);
    }

    private static FakeWorldAtlas AtlasOf(int tier)
    {
        FakeWorldAtlas atlas = new();
        atlas.Islands[0] = FakeWorldAtlas.IslandAt("island", WorldPosition.Origin, tier);
        return atlas;
    }

    private void Build()
    {
        _world.Social.Change(register => register.FoundAlliance(Ayla.Uid, "The Cardinals", "", "", DateTimeOffset.UnixEpoch).Uid);
        _world.Queue.RunAll<NewsArrived>(_world.Events);
        Place(Tower, Slot);
        foreach (ClientId client in (ClientId[])[Client, OtherClient])
        {
            _world.Events.Publish(new PrefabLoaded(client, Built.Prefab));
        }

        _world.Drain();
    }

    private void Place(int item, int slot)
    {
        _world.HotBarProtocol.SelectedSlot = slot;
        _world.Update(Client, IdOf(Client), PlayerComponents.Interaction);
        _world.HotBarProtocol.SelectedSlot = null;
        _world.PlacingProtocol.Request = new PlaceRequest(item, Spot, Quaternion.Identity, Parent: null, new LocalPlace(Vector3.Zero, Quaternion.Identity));
        _world.Update(Client, IdOf(Client), PlayerComponents.Placing);
        _world.PlacingProtocol.Request = null;
    }

    private void Ask(ClientId client, TowerRequest request)
    {
        _world.TowerProtocol.Request = request;
        _world.Events.Publish(new CommandReceived(client, 5, Built.Id, new ComponentPayload(new ComponentId(1272), [])));
        _world.TowerProtocol.Request = null;
    }

    private void Salvage()
    {
        _world.SalvagerProtocol.Shots.Add(new SalvagerShot(Built.Id, Spot));
        _world.Update(Client, IdOf(Client), PlayerComponents.Salvager);
        _world.SalvagerProtocol.Shots.Clear();
    }

    private void Wait(TimeSpan time)
    {
        _world.Clock.Advance(time);
        _world.Events.Publish(new SecondPassed(TimeSpan.FromSeconds(1)));
    }

    private EntityId IdOf(ClientId client) => _world.SessionOf(client).Player.Id;
}
