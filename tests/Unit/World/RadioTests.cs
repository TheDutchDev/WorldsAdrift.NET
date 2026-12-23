using System.Numerics;
using WorldsAdrift.Domain.Ships;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Ships;

namespace WorldsAdrift.Unit.World;

public sealed class RadioTests
{
    [Fact]
    public void Only_one_player_at_a_time_wears_the_headphones()
    {
        PlayerEntity ayla = TestPlayers.At(WorldPosition.Origin);
        PlayerEntity bram = TestPlayers.At(WorldPosition.Origin);
        RadioEntity radio = new(new EntityId(3), new ShipPart(new FakeShipPartCatalog().Find("core")!, Design: null, []), WorldPosition.Origin, Quaternion.Identity);

        Assert.True(radio.Toggle(ayla));
        Assert.False(radio.Toggle(bram));
        Assert.Equal(ayla, radio.User);

        Assert.True(radio.Toggle(ayla));
        Assert.True(radio.Toggle(bram));
        Assert.Equal(bram, radio.User);
    }
}
