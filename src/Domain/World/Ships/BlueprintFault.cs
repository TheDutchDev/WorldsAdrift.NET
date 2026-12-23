namespace WorldsAdrift.Domain.World.Ships;

/// <summary>Why something on a blueprint cannot be built.</summary>
public enum BlueprintFault
{
    /// <summary>Nobody who may use the shipyard knows how.</summary>
    UnknownSchematic,

    MissingMaterials,

    /// <summary>It will not be built, but materials for it are still there.</summary>
    UnneededMaterials,
}
