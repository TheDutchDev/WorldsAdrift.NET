using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Chatting;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Moving;
using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Unit.World;

public sealed class ChattingTests
{
    private const string Confirmed = "answer 5: 9001";
    private const string HeardBySpeaker = "command 2: 9002";
    private const string HeardByOther = "command 3: 9002";

    private static readonly ClientId Speaker = new(7);
    private static readonly ClientId Listener = new(8);
    private static readonly EntityId ListeningPlayer = new(3);

    private readonly WorldFixture _world = new(new WorldOptions { IslandPrefab = "island" });

    public ChattingTests()
    {
        _world.Enter(Speaker, new Character(CharacterUid.New()));
        _world.Enter(Listener, new Character(CharacterUid.New()));
    }

    [Theory]
    [InlineData(ChatChannel.Local, 150, true)]
    [InlineData(ChatChannel.Local, 300, false)]
    [InlineData(ChatChannel.Shout, 300, true)]
    [InlineData(ChatChannel.Shout, 1500, false)]
    [InlineData(ChatChannel.Crew, 0, false)]
    public void How_far_a_message_reaches_depends_on_the_channel(ChatChannel channel, float distance, bool isHeard)
    {
        _world.MovementProtocol.Movement = new Movement(new WorldPosition(distance, -29, 0), Rotation: null);
        _world.Update(Listener, ListeningPlayer, PlayerComponents.Movement);
        _world.Drain();

        Say(new ChatMessage(channel, "Hello", 1));

        Assert.Equal(isHeard ? [Confirmed, HeardBySpeaker, HeardByOther] : [Confirmed, HeardBySpeaker], _world.Drain());
    }

    [Fact]
    public void Other_commands_are_not_chat()
    {
        Say(null);

        Assert.Empty(_world.Drain());
    }

    private void Say(ChatMessage? message)
    {
        _world.ChatProtocol.Message = message;
        _world.Events.Publish(new CommandReceived(Speaker, 5, new EntityId(2), new ComponentPayload(new ComponentId(9001), [])));
    }
}
