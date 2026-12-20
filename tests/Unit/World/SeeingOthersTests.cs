using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Unit.World;

public sealed class SeeingOthersTests
{
    private static readonly ClientId First = new(7);
    private static readonly ClientId Second = new(8);
    private static readonly EntityId FirstPlayer = new(2);

    private readonly WorldFixture _world = new(new WorldOptions { IslandPrefab = "island" });

    [Fact]
    public void Players_see_each_other_as_ordinary_travellers_without_control()
    {
        _world.Enter(First, NewCharacter());
        _world.Enter(Second, NewCharacter());

        _world.Events.Publish(new PrefabLoaded(First, WorldFixture.OtherPlayer));
        Assert.Equal(["entity 3 Traveller, components 190602, authority "], _world.Drain());

        _world.Events.Publish(new PrefabLoaded(Second, WorldFixture.OtherPlayer));
        Assert.Equal(["entity 2 Traveller, components 190602, authority "], _world.Drain());
    }

    [Fact]
    public void What_one_player_does_is_shown_to_the_other_only()
    {
        BothEnter();

        _world.Update(First, FirstPlayer, PlayerComponents.Interaction);

        Assert.Equal(["update 2: 1211"], _world.Drain());
    }

    [Fact]
    public void Nobody_can_act_for_someone_else()
    {
        BothEnter();

        _world.Update(Second, FirstPlayer, PlayerComponents.Interaction);

        Assert.Empty(_world.Components.Applied);
        Assert.Empty(_world.Drain());
    }

    [Fact]
    public void A_player_who_leaves_disappears()
    {
        BothEnter();

        _world.Events.Publish(new ClientDisconnected(First));

        Assert.Equal(["remove 2"], _world.Drain());
    }

    private void BothEnter()
    {
        _world.Enter(First, NewCharacter());
        _world.Enter(Second, NewCharacter());
        _world.Events.Publish(new PrefabLoaded(First, WorldFixture.OtherPlayer));
        _world.Events.Publish(new PrefabLoaded(Second, WorldFixture.OtherPlayer));
        _world.Drain();
    }

    private static Character NewCharacter() => new(CharacterUid.New());
}
