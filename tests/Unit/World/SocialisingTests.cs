using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Chatting;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Moving;
using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.Social;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Unit.World;

public sealed class SocialisingTests
{
    private const string HeardByBram = "command 3: 9002";

    private static readonly ClientId Ayla = new(7);
    private static readonly ClientId Bram = new(8);
    private static readonly EntityId AylaPlayer = new(2);
    private static readonly EntityId BramPlayer = new(3);

    private readonly WorldFixture _world = new(new WorldOptions());
    private readonly Character _ayla = new(CharacterUid.New(), "Ayla");
    private readonly Character _bram = new(CharacterUid.New(), "Bram");

    public SocialisingTests()
    {
        _world.Enter(Ayla, _ayla);
        _world.Enter(Bram, _bram);
    }

    [Fact]
    public void Everyone_sees_who_belongs_to_a_crew()
    {
        JoinCrew();

        IReadOnlyList<string> sent = _world.Drain();
        Assert.Contains(sent, message => message.Contains("6925", StringComparison.Ordinal));
        Assert.Contains(sent, message => message.StartsWith("command 2: 6923", StringComparison.Ordinal));
        Assert.True(PlayerOf(Ayla).Affiliation.SharesCrewWith(PlayerOf(Bram).Affiliation));
    }

    [Theory]
    [InlineData(ChatChannel.Crew)]
    [InlineData(ChatChannel.Alliance)]
    public void Who_belongs_together_hears_each_other_anywhere(ChatChannel channel)
    {
        MoveBramAway();
        Assert.DoesNotContain(HeardByBram, Say(channel));

        JoinCrew();
        JoinAlliance();
        _world.Drain();

        Assert.Contains(HeardByBram, Say(channel));
    }

    [Fact]
    public void The_beacon_takes_a_player_to_the_chamber_nearest_to_the_leader_once_in_a_while()
    {
        JoinCrew();
        MoveBramAway();

        UseBeacon(Bram);

        Assert.Equal(_world.Find<IslandEntity>().Single().Arrival, PlayerOf(Bram).Position);
        Assert.True(PlayerOf(Bram).IsTravelling);
        PlayerOf(Bram).EndJourney();
        MoveBramAway();
        UseBeacon(Bram);
        Assert.False(PlayerOf(Bram).IsTravelling);
    }

    [Fact]
    public void The_beacon_does_nothing_for_the_leader()
    {
        JoinCrew();

        UseBeacon(Ayla);

        Assert.False(PlayerOf(Ayla).IsTravelling);
    }

    private PlayerEntity PlayerOf(ClientId client) => _world.SessionOf(client).Player;

    private void JoinCrew() => Join(register => register.FoundCrew(_ayla.Uid, DateTimeOffset.UnixEpoch));

    private void JoinAlliance() => Join(register => register.FoundAlliance(_ayla.Uid, "The Cardinals", "", "", DateTimeOffset.UnixEpoch));

    private void Join(Func<SocialRegister, SocialGroup> found)
    {
        _world.Social.Change(register =>
        {
            SocialGroup group = found(register);
            register.Accept(_bram.Uid, register.Invite(_ayla.Uid, group.Uid, _bram.Uid, "", DateTimeOffset.UnixEpoch).Uid, DateTimeOffset.UnixEpoch);
            return group.Uid;
        });
        _world.Queue.RunAll<NewsArrived>(_world.Events);
    }

    private void MoveBramAway()
    {
        _world.MovementProtocol.Movement = new Movement(new WorldPosition(1200, -29, 0), Rotation: null);
        _world.Update(Bram, BramPlayer, PlayerComponents.Movement);
        _world.Drain();
    }

    private IReadOnlyList<string> Say(ChatChannel channel)
    {
        _world.ChatProtocol.Message = new ChatMessage(channel, "Hello", 1);
        _world.Events.Publish(new CommandReceived(Ayla, 5, AylaPlayer, new ComponentPayload(new ComponentId(9001), [])));
        return _world.Drain();
    }

    private void UseBeacon(ClientId client)
    {
        _world.SocialProtocol.WantsBeacon = true;
        _world.Events.Publish(new CommandReceived(client, 5, PlayerOf(client).Id, new ComponentPayload(new ComponentId(9001), [])));
    }
}
