using System.Numerics;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Creatures;
using WorldsAdrift.Domain.World.Physics;
using WorldsAdrift.Unit.Items;

namespace WorldsAdrift.Unit.World;

public sealed class CreatureFlightTests
{
    private static readonly TimeSpan Tick = TimeSpan.FromSeconds(0.05);

    private readonly CreatureEntity _creature = new(
        new EntityId(5), new Herd(TestSpecies.Manta, new IslandEntity(new EntityId(1), FakeWorldAtlas.IslandAt("island", WorldPosition.Origin))), TestItems.Oak, new BodyModel("manta", 6, 0, 0, []), maturity: 1, WorldPosition.Origin);

    [Fact]
    public void It_arrives_with_its_nose_in_front()
    {
        _creature.Flight.GoTo(new WorldPosition(40, 0, 0));

        for (int i = 0; i < 200 && !_creature.Flight.IsOver(_creature.Position); i++)
        {
            _creature.Fly(Tick);
        }

        Assert.True((_creature.Position - new WorldPosition(40, 0, 0)).Length() < 3);
        Assert.True(Vector3.Transform(Vector3.UnitZ, _creature.Rotation).X > 0.95f);
        Assert.Equal(TestSpecies.Manta.CruisingSpeed, _creature.Flight.Velocity.Length(), precision: 1);
    }

    [Fact]
    public void It_gives_up_on_a_place_it_cannot_reach()
    {
        _creature.Flight.GoTo(new WorldPosition(400, 0, 0));

        _creature.Fly(TimeSpan.FromSeconds(16));

        Assert.True(_creature.Flight.IsOver(_creature.Position));
    }

    [Fact]
    public void An_angry_one_dives_at_the_player_again_and_again()
    {
        PlayerEntity player = TestPlayers.At(new WorldPosition(15, -10, 15));
        _creature.Temper.Provoke(player);

        int attacks = 0;
        bool wasNear = false;
        for (int i = 0; i < 20 * 30; i++)
        {
            _creature.Fly(Tick);
            bool isNear = (player.Position - _creature.Position).Length() < 3;
            attacks += isNear && !wasNear ? 1 : 0;
            wasNear = isNear;
        }

        Assert.InRange(attacks, 3, 15);
    }
}
