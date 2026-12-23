using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Surviving;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Unit.World;

internal sealed class FakeHealthProtocol : IHealthProtocol
{
    public int Damage { get; set; }

    public RevivalRequest Request { get; set; }

    public int ReadDamage(ComponentPayload update) => Damage;

    public IReadOnlyList<RevivalRequest> ReadRevival(ComponentPayload update) => [Request];

    public ComponentPayload Describe(Health health) => new(new ComponentId(1077), []);

    public ComponentPayload ShowDeathScreen(PlayerEntity player, RevivalOptions options) => new(new ComponentId(1092), []);

    public IReadOnlyList<ComponentPayload> Carry(PlayerEntity player, WorldEntity ground) => [new(new ComponentId(190605), [])];

    public ComponentPayload Welcome() => new(new ComponentId(1092), []);

    public ComponentPayload SetFree(PlayerEntity player) => new(new ComponentId(190605), []);
}
