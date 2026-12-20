using System.Buffers;
using Google.Protobuf;

namespace WorldsAdrift.Transport;

/// <summary>On the wire every message is preceded by its length as a protobuf varint.</summary>
internal static class MessageFrame
{
    private const int MaxLength = 4 * 1024 * 1024;
    private const int MaxPrefixLength = 5;

    public static byte[] Write(IMessage message)
    {
        using MemoryStream frame = new();
        message.WriteDelimitedTo(frame);
        return frame.ToArray();
    }

    /// <summary>Takes the first complete message off the buffer. Returns false when more data is needed.</summary>
    public static bool TryRead(ref ReadOnlySequence<byte> buffer, out ReadOnlySequence<byte> message)
    {
        message = default;
        SequenceReader<byte> reader = new(buffer);
        if (!TryReadLength(ref reader, out int length) || reader.Remaining < length)
        {
            return false;
        }

        message = reader.UnreadSequence.Slice(0, length);
        buffer = reader.UnreadSequence.Slice(length);
        return true;
    }

    private static bool TryReadLength(ref SequenceReader<byte> reader, out int length)
    {
        long value = 0;
        length = 0;
        for (int index = 0; index < MaxPrefixLength; index++)
        {
            if (!reader.TryRead(out byte part))
            {
                return false;
            }

            value |= (long)(part & 0x7F) << (7 * index);
            if (part < 0x80)
            {
                length = value <= MaxLength ? (int)value : throw new InvalidDataException($"A message of {value} bytes is too long.");
                return true;
            }
        }

        throw new InvalidDataException("The message length is malformed.");
    }
}
