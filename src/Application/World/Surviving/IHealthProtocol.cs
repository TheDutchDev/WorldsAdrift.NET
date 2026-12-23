using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Surviving;

public interface IHealthProtocol
{
    /// <summary>How hard the player fell or was hit, as the client works it out.</summary>
    int ReadDamage(ComponentPayload update);

    IReadOnlyList<RevivalRequest> ReadRevival(ComponentPayload update);

    ComponentPayload Describe(Health health);

    ComponentPayload ShowDeathScreen(PlayerEntity player, RevivalOptions options);

    /// <summary>Takes the player to its new position, and waits there until the client has loaded the ground.</summary>
    IReadOnlyList<ComponentPayload> Carry(PlayerEntity player, WorldEntity ground);

    ComponentPayload Welcome();

    /// <summary>Lets the player walk again on the ship that carried the player so far.</summary>
    ComponentPayload SetFree(PlayerEntity player);
}
