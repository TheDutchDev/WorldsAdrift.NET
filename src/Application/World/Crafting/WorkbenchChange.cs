using WorldsAdrift.Domain.Crafting;

namespace WorldsAdrift.Application.World.Crafting;

/// <summary>Something a player asks to do at the workbench. Returns false when it is not possible.</summary>
public delegate bool WorkbenchChange(Workbench workbench);
