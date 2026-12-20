using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Unit.World;

public sealed class WorldServerTests
{
    private static readonly ClientId Client = new(7);
    private static readonly EntityId Island = new(1);
    private static readonly EntityId Player = new(2);
    private static readonly ComponentId ToolRequest = PlayerComponents.Interaction;

    private readonly WorldFixture _world = new(new WorldOptions { IslandPrefab = "island" });

    [Fact]
    public void Entities_appear_completely_once_both_prefabs_are_loaded()
    {
        _world.Events.Publish(new ClientConnected(Client, NewCharacter()));
        Assert.Equal(["load island", "load Traveller@Player"], _world.Drain());

        _world.Events.Publish(new PrefabLoaded(Client, WorldFixture.OwnPlayer));
        Assert.Empty(_world.Drain());

        _world.Events.Publish(new PrefabLoaded(Client, WorldFixture.Island));
        Assert.Equal(
            [
                "entity 1 island, components 190602, authority ",
                $"entity 2 Traveller@Player, components 190602, authority {string.Join(',', FakeComponentStore.ClientOwned.Select(component => component.Value))}",
            ],
            _world.Drain());

        _world.Events.Publish(new PrefabLoaded(Client, WorldFixture.Island));
        Assert.Empty(_world.Drain());
    }

    [Fact]
    public void An_update_is_applied_without_an_echo()
    {
        _world.Enter(Client, NewCharacter());

        _world.Update(Client, Player, ToolRequest);

        Assert.Equal([ToolRequest.Value], _world.Components.Applied);
        Assert.Empty(_world.Drain());
    }

    [Fact]
    public void A_reference_data_request_is_answered()
    {
        _world.Enter(Client, NewCharacter());

        _world.Update(Client, Player, PlayerComponents.ReferenceDataRequest);

        Assert.Equal(["update 2: 1097"], _world.Drain());
    }

    [Fact]
    public void Heartbeats_go_to_clients_that_have_entered_the_world()
    {
        _world.Events.Publish(new ClientConnected(Client, NewCharacter()));
        _world.Drain();
        _world.Events.Publish(new HeartbeatDue());
        Assert.Empty(_world.Drain());

        _world.Events.Publish(new PrefabLoaded(Client, WorldFixture.Island));
        _world.Events.Publish(new PrefabLoaded(Client, WorldFixture.OwnPlayer));
        _world.Drain();
        _world.Events.Publish(new HeartbeatDue());

        Assert.Equal(["update 2: 1006"], _world.Drain());
    }

    [Fact]
    public void Updates_the_client_has_no_authority_for_are_ignored()
    {
        _world.Enter(Client, NewCharacter());

        _world.Update(Client, Player, new ComponentId(1077));
        _world.Update(Client, Island, PlayerComponents.InventoryRequest);
        _world.Update(Client, Island, PlayerComponents.CraftingRequest);

        Assert.Empty(_world.Components.Applied);
        Assert.Empty(_world.Drain());
    }

    [Fact]
    public void Disconnecting_removes_the_player_but_keeps_the_island()
    {
        _world.Enter(Client, NewCharacter());

        _world.Events.Publish(new ClientDisconnected(Client));

        Assert.Equal([Player], _world.Components.Forgotten);
        _world.Events.Publish(new HeartbeatDue());
        Assert.Empty(_world.Drain());
    }

    [Fact]
    public void Requests_to_leave_are_answered()
    {
        _world.Enter(Client, NewCharacter());

        _world.Update(Client, Player, PlayerComponents.LogoutRequest);

        Assert.Equal(["update 2: 5", "update 2: 100", "update 2: 101"], _world.Drain());
    }

    private static Character NewCharacter() => new(CharacterUid.New());
}
