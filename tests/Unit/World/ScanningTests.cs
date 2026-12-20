using System.Numerics;
using WorldsAdrift.Application.Characters;
using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Scanning;
using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Islands;

namespace WorldsAdrift.Unit.World;

public sealed class ScanningTests
{
    private const string Databank = "DataBank_001";
    private static readonly ClientId Client = new(7);

    private readonly WorldFixture _world = new(new WorldOptions { IslandPrefab = "island" });
    private readonly Character _character = new(CharacterUid.New());

    [Fact]
    public void A_databank_teaches_a_player_something_once()
    {
        Start(WithDatabanks(1));
        EntityId databank = _world.EntitiesOf(Databank).Single();

        ScanReport first = Scan(databank);
        ScanReport second = Scan(databank);

        Assert.Equal((ScanOutcome.Learned, 25), (first.Outcome, first.KnowledgeGained));
        Assert.Equal((ScanOutcome.AlreadyKnown, 0), (second.Outcome, second.KnowledgeGained));
        Assert.Equal((25, 25), (Saved.Points, Saved.LifetimePoints));
    }

    [Fact]
    public void A_databank_is_still_known_after_a_restart()
    {
        Start(WithDatabanks(1));
        Scan(_world.EntitiesOf(Databank).Single());

        WorldFixture restarted = new(new WorldOptions { IslandPrefab = "island" }, _world.Knowledge);
        Start(restarted, WithDatabanks(1));

        Assert.Equal(ScanOutcome.AlreadyKnown, Scan(restarted, restarted.EntitiesOf(Databank).Single()).Outcome);
    }

    [Fact]
    public void A_resource_tells_what_it_is_made_of()
    {
        Start(new IslandLayout([], [], [new Spot(WorldPosition.Origin, Quaternion.Identity)], [], []));

        ScanReport report = Scan(_world.EntitiesOf("Egg").Single());

        Assert.Equal((ScanOutcome.Information, "Fuel"), (report.Outcome, report.Text.Title));
        Assert.Contains("Quality: ", report.Text.Description);
    }

    [Fact]
    public void Knowledge_is_forgotten_with_the_character()
    {
        Start(WithDatabanks(1));
        Scan(_world.EntitiesOf(Databank).Single());

        _world.Events.Publish(new CharacterDeleted(_character.Uid));

        Assert.Null(_world.Knowledge.Find(_character.Uid));
    }

    private Knowledge Saved => _world.Knowledge.Find(_character.Uid)!;

    private static IslandLayout WithDatabanks(int count) => new(
        [], [], [], [], [.. Enumerable.Range(0, count).Select(i => new PrefabSpot(Databank, new WorldPosition(i * 100, 0, 0), Quaternion.Identity))]);

    private void Start(IslandLayout layout) => Start(_world, layout);

    private void Start(WorldFixture world, IslandLayout layout)
    {
        world.Layouts.Layout = layout;
        world.Events.Publish(new WorldStarted());
        world.Enter(Client, _character);
        foreach (string prefab in new[] { "EggHolder", "Egg", Databank })
        {
            world.Events.Publish(new PrefabLoaded(Client, new Prefab(prefab)));
        }
    }

    private ScanReport Scan(EntityId target) => Scan(_world, target);

    private static ScanReport Scan(WorldFixture world, EntityId target)
    {
        world.ScannerProtocol.Reports.Clear();
        world.ScannerProtocol.Scan = new Scan(target, WorldPosition.Origin);
        world.Update(Client, world.EntitiesOf("Traveller").Single(), PlayerComponents.Scanner);
        return Assert.Single(world.ScannerProtocol.Reports);
    }
}
