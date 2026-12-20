namespace WorldsAdrift.Transport;

public sealed class TransportOptions
{
    /// <summary>The address the world listens on and tells clients to connect to. The default only accepts clients on this PC.</summary>
    public string Address { get; init; } = "127.0.0.1";

    /// <summary>How long a client may take to connect after it logged in.</summary>
    public TimeSpan ConnectTimeout { get; init; } = TimeSpan.FromSeconds(30);
}
