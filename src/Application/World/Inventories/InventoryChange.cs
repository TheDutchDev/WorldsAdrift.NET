namespace WorldsAdrift.Application.World.Inventories;

/// <summary>Something a player asks to do with the inventories within reach. Returns false when it is not possible.</summary>
public delegate bool InventoryChange(InventoryAccess inventories);
