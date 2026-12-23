namespace WorldsAdrift.GameSchema.Social;

/// <summary>The JSON in which clients get news about their crew or alliance.</summary>
internal sealed record PubSubMessage(string Uid, string EntityType, string EventType, ChangeList ChangeList);
