namespace WorldsAdrift.Application.World.Shipbuilding;

/// <param name="Slot">Which design gets another name.</param>
/// <param name="Name">The new name.</param>
/// <param name="Number">The client's number for the request.</param>
public sealed record HullRenaming(int Slot, string Name, int Number);
