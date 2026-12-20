namespace WorldsAdrift.Domain.Ships;

public interface IHullCatalog
{
    /// <summary>What a new character starts with.</summary>
    IReadOnlyList<HullDesign> StandardDesigns { get; }
}
