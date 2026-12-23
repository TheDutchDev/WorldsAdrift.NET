namespace WorldsAdrift.Domain.World.Projectiles;

/// <summary>Something that can explode once.</summary>
public interface IExplosive
{
    Blast Blast { get; }

    /// <summary>Whether it has exploded.</summary>
    bool IsSpent { get; }

    void Explode();
}
