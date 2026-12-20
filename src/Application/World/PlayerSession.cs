using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World;

/// <summary>The connection of someone who plays the game.</summary>
public sealed class PlayerSession(ClientId client, PlayerEntity player) : WorldSession(client)
{
    public PlayerEntity Player { get; } = player;

    public bool HasEntered => Sees(Player);

    /// <summary>The player needs ground to stand on, so nothing may overtake the island until the player is there.</summary>
    protected override bool KeepsOrder => !HasEntered;

    public override Prefab PrefabOf(WorldEntity entity) => entity.PrefabSeenBy(Player);

    public override ComponentOwner? RoleFor(WorldEntity entity) => entity.IsControlledBy(Player) ? ComponentOwner.Client : null;
}
