using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Surviving;

public interface IHealthProtocol
{
    /// <summary>How hard the player fell or was hit, as the client works it out.</summary>
    int ReadDamage(ComponentPayload update);

    IReadOnlyList<RevivalRequest> ReadRevival(ComponentPayload update);

    ComponentPayload Describe(Health health);

    ComponentPayload ShowDeathScreen(Health health);

    /// <summary>Takes the player to its new position, and waits there until the client has loaded the ground.</summary>
    IReadOnlyList<ComponentPayload> Carry(PlayerEntity player, WorldEntity ground);

    ComponentPayload Welcome();
}
