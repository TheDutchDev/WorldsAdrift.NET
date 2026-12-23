namespace WorldsAdrift.GameSchema.Items;

/// <summary>The modes of the gauntlet. The values are those of the client's ToolType.</summary>
[Flags]
internal enum ToolType
{
    Salvage = 2,
    Scan = 4,
    Repair = 8,
    Build = 16,
}
