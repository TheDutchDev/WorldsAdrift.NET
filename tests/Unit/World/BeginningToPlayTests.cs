using WorldsAdrift.Application.World;
using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Unit.World;

public sealed class BeginningToPlayTests
{
    private static readonly ClientId Ayla = new(1);

    private readonly WorldFixture _world = new(new WorldOptions());

    [Fact]
    public void The_player_becomes_active_once_the_client_is_ready()
    {
        _world.Enter(Ayla, new Character(CharacterUid.New(), "Ayla"));
        PlayerEntity player = _world.SessionOf(Ayla).Player;
        _world.Drain();

        _world.LoadingProtocol.IsLoaded = false;
        _world.Update(Ayla, player.Id, PlayerComponents.LoadingResponse);
        Assert.False(player.IsActive);

        _world.LoadingProtocol.IsLoaded = true;
        _world.Update(Ayla, player.Id, PlayerComponents.LoadingResponse);
        Assert.True(player.IsActive);
        Assert.Single(_world.Drain(), sent => sent.Contains("190002"));

        _world.Update(Ayla, player.Id, PlayerComponents.LoadingResponse);
        Assert.DoesNotContain(_world.Drain(), sent => sent.Contains("190002"));
    }
}
