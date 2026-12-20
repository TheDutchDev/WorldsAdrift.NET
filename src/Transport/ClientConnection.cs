using System.Buffers;
using System.IO.Pipelines;
using System.Net.Sockets;
using System.Threading.Channels;
using WorldsAdrift.Application.World;
using WorldsAdrift.Transport.Messages;

namespace WorldsAdrift.Transport;

/// <summary>
/// One client's connection, which may consist of several parallel TCP streams. The client reads all of them;
/// this server writes to the first, which keeps its messages in order. Only boundaries of critical sections go to all.
/// </summary>
internal sealed class ClientConnection(ClientId client, IReadOnlyList<NetworkStream> streams)
{
    private readonly Channel<ToWorker> _outgoing = Channel.CreateUnbounded<ToWorker>(new UnboundedChannelOptions { SingleReader = true });

    public ClientId Client { get; } = client;

    /// <summary>Queues a message. Never blocks, so a slow client cannot hold up the world.</summary>
    public void Send(ToWorker message) => _outgoing.Writer.TryWrite(message);

    /// <summary>Runs until either side closes one of the streams.</summary>
    public async Task Run(Action<FromWorker> receive, CancellationToken cancellation)
    {
        using CancellationTokenSource closing = CancellationTokenSource.CreateLinkedTokenSource(cancellation);
        List<Task> loops = [Write(closing.Token), .. streams.Select(stream => Read(stream, receive, closing.Token))];
        try
        {
            await await Task.WhenAny(loops);
        }
        finally
        {
            await closing.CancelAsync();
            await Task.WhenAll(loops).ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);
        }
    }

    private static async Task Read(NetworkStream stream, Action<FromWorker> receive, CancellationToken cancellation)
    {
        PipeReader reader = PipeReader.Create(stream, new StreamPipeReaderOptions(leaveOpen: true));
        while (true)
        {
            ReadResult result = await reader.ReadAsync(cancellation);
            ReadOnlySequence<byte> buffer = result.Buffer;
            while (MessageFrame.TryRead(ref buffer, out ReadOnlySequence<byte> message))
            {
                receive(FromWorker.Parser.ParseFrom(message));
            }

            reader.AdvanceTo(buffer.Start, buffer.End);
            if (result.IsCompleted)
            {
                return;
            }
        }
    }

    private async Task Write(CancellationToken cancellation)
    {
        await foreach (ToWorker message in _outgoing.Reader.ReadAllAsync(cancellation))
        {
            if (message.CriticalSectionBoundary is null)
            {
                await streams[0].WriteAsync(MessageFrame.Write(message), cancellation);
            }
            else
            {
                await WriteToEveryStream(message, cancellation);
            }
        }
    }

    /// <summary>The client waits until a boundary has arrived on every stream, and tells the streams apart by channel id.</summary>
    private async Task WriteToEveryStream(ToWorker message, CancellationToken cancellation)
    {
        for (int channel = 0; channel < streams.Count; channel++)
        {
            ToWorker copy = new(message) { ChannelId = (uint)channel };
            await streams[channel].WriteAsync(MessageFrame.Write(copy), cancellation);
        }
    }
}
