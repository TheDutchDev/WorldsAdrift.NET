namespace WorldsAdrift.Domain.World.Resources;

/// <summary>Something that is stuck to something else until it comes loose and falls.</summary>
public interface ILodged
{
    WorldEntity Support { get; }

    bool IsLodged { get; }
}
