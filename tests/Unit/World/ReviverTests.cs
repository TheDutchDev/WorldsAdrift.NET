using System.Numerics;
using WorldsAdrift.Domain.Ships;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Ships;

namespace WorldsAdrift.Unit.World;

public sealed class ReviverTests
{
    [Fact]
    public void A_revival_costs_more_from_further_away()
    {
        Assert.Equal(0, ReviverEntity.CostOver(500));
        Assert.InRange(ReviverEntity.CostOver(5_000), 0.05f, 0.2f);
        Assert.Equal(ReviverEntity.MostNeeded, ReviverEntity.CostOver(50_000));
    }

    [Fact]
    public void Only_without_any_charge_a_long_way_is_too_much()
    {
        ReviverEntity reviver = Reviver(charge: 0.1f);

        Assert.True(reviver.Discharge(50_000));
        Assert.Equal(0, reviver.Charge);
        Assert.True(reviver.Discharge(500));
        Assert.False(reviver.Discharge(50_000));
    }

    [Fact]
    public void It_does_not_hold_more_than_a_full_charge()
    {
        ReviverEntity reviver = Reviver(charge: 0.9f);

        Assert.True(reviver.Recharge(0.5f));
        Assert.Equal(1, reviver.Charge);
        Assert.False(reviver.Recharge(0.5f));
    }

    [Fact]
    public void Its_owner_and_charge_are_remembered()
    {
        ReviverEntity reviver = Reviver(charge: 0.5f);
        PlayerEntity player = TestPlayers.At(WorldPosition.Origin);

        reviver.Register(player);

        Assert.Equal((player.Character.Uid, 0.5f), (reviver.Part.Owner!.Character, reviver.Part.Charge));
    }

    private static ReviverEntity Reviver(float charge) => new(
        new EntityId(3),
        new ShipPart(new FakeShipPartCatalog().Find("reviver")!, Design: null, []) { Charge = charge },
        WorldPosition.Origin,
        Quaternion.Identity);
}
