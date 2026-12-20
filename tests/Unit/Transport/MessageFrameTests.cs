using System.Buffers;
using WorldsAdrift.Transport;
using WorldsAdrift.Transport.Messages;

namespace WorldsAdrift.Unit.Transport;

public sealed class MessageFrameTests
{
    [Fact]
    public void Messages_are_read_back_one_by_one()
    {
        ToWorker first = new() { AddEntity = new AddEntity { EntityId = 1, Prefab = new string('a', 300) } };
        ToWorker second = new() { AddEntity = new AddEntity { EntityId = 2 } };
        ReadOnlySequence<byte> buffer = new([.. MessageFrame.Write(first), .. MessageFrame.Write(second)]);

        Assert.True(MessageFrame.TryRead(ref buffer, out ReadOnlySequence<byte> message));
        Assert.Equal(first, ToWorker.Parser.ParseFrom(message));
        Assert.True(MessageFrame.TryRead(ref buffer, out message));
        Assert.Equal(second, ToWorker.Parser.ParseFrom(message));
        Assert.False(MessageFrame.TryRead(ref buffer, out _));
    }

    [Theory]
    [InlineData(new byte[0])]
    [InlineData(new byte[] { 0x80 })]
    [InlineData(new byte[] { 3, 1, 2 })]
    public void An_incomplete_message_stays_in_the_buffer(byte[] received)
    {
        ReadOnlySequence<byte> buffer = new(received);

        Assert.False(MessageFrame.TryRead(ref buffer, out _));
        Assert.Equal(received.Length, buffer.Length);
    }

    [Theory]
    [InlineData(new byte[] { 0xFF, 0xFF, 0xFF, 0x7F })]
    [InlineData(new byte[] { 0x80, 0x80, 0x80, 0x80, 0x80, 0x01 })]
    public void An_unreasonable_length_is_refused(byte[] received) => Assert.Throws<InvalidDataException>(() =>
    {
        ReadOnlySequence<byte> buffer = new(received);
        MessageFrame.TryRead(ref buffer, out _);
    });
}
