namespace WorldsAdrift.Api.Requests;

/// <summary>Sent by the game's SpatialOS library. Every value is a string, and MetaData holds a JSON object of its own.</summary>
public sealed record WorldLoginRequest(string MetaData, string LinkProtocol, string MultiplexLevel);
