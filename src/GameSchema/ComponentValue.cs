namespace WorldsAdrift.GameSchema;

/// <summary>The current value of one component of one entity.</summary>
internal sealed record ComponentValue(ComponentTemplate Template, object Data);
