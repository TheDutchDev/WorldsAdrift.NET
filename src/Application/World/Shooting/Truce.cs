using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Shooting;

/// <summary>Decides whether players can harm each other and each other's ships.</summary>
public sealed class Truce(GameWorld world, WorldOptions options)
{
    /// <summary>The tier of the Badlands.</summary>
    private const int LawlessTier = 4;

    public bool ProtectsPlayersAt(WorldPosition position) =>
        options.WarRules == WarRules.OnlyInTheBadlands && world.RegionOf(position).Tier < LawlessTier;
}
