using WorldsAdrift.Domain.Items;

namespace WorldsAdrift.Application.World.Inventories;

/// <summary>Something a player asks to do with the inventory. Returns false when it is not possible.</summary>
public delegate bool InventoryChange(Inventory inventory);
