namespace WorldsAdrift.Application.World.Shipbuilding;

/// <summary>What a player wants to do with a blueprint. Returns why that is not possible, or null when it is done.</summary>
public delegate string? BlueprintRequest(DraftingOffice office, PlayerSession session);
