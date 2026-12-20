namespace WorldsAdrift.Domain.Characters;

/// <summary>Names a databank in a way that stays the same when the server restarts.</summary>
public readonly record struct DatabankId(string Value);
