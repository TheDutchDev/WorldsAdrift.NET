namespace WorldsAdrift.Api.Requests;

/// <summary>Sent by the game's SpatialOS library. Every value is a string, and MetaData holds a JSON object of its own.</summary>
/// <param name="Engine">The kind of program: a client, or the one that calculates the physics.</param>
public sealed record WorldLoginRequest(string? Engine, string MetaData, string LinkProtocol, string MultiplexLevel);
