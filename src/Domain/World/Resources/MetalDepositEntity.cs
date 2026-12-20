using WorldsAdrift.Domain.World.Islands;

namespace WorldsAdrift.Domain.World.Resources;

/// <summary>
/// A rock with pieces of metal in it. After enough hits it bursts, and the pieces that nobody took yet come loose.
/// The client does not tell whether a shot hit the shell or the rock inside, so every hit counts.
/// </summary>
public sealed class MetalDepositEntity(EntityId id, MetalDepositSpot spot, RockShape shape, Material metal)
    : ResourceEntity(id, new Prefab("metal_deposit_entity"), spot.Position, spot.Rotation, metal), IRegrowing
{
    public const int MaxHealth = 15;

    private readonly List<WorldPosition> _hits = [];

    public RockShape Shape { get; } = shape;

    public Spot Spot { get; } = spot;

    public WorldEntity Remains => this;

    public int Health => MaxHealth - _hits.Count;

    public bool IsBroken => Health == 0;

    /// <summary>Where the rock was hit, so that players who come later see the same damage.</summary>
    public IReadOnlyList<WorldPosition> Hits => _hits;

    /// <summary>What is stuck in the rock.</summary>
    public List<DepositPieceEntity> Pieces { get; } = [];

    /// <summary>Returns false when there is nothing left to hit.</summary>
    public bool Hit(WorldPosition point)
    {
        if (IsBroken)
        {
            return false;
        }

        _hits.Add(point);
        return true;
    }
}
