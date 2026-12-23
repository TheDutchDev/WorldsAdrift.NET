namespace WorldsAdrift.Application.World.Conquering;

/// <param name="Kind">What the player wants.</param>
/// <param name="Text">The name of the tower or the message to broadcast.</param>
/// <param name="Hour">From when the tower can be attacked.</param>
public sealed record TowerRequest(TowerRequestKind Kind, string Text = "", int Hour = 0);
