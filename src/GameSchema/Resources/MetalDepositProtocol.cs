using System.Numerics;
using Bossa.Travellers.Items;
using Bossa.Travellers.Materials;
using Improbable.Math;
using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Resources;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Resources;

namespace WorldsAdrift.GameSchema.Resources;

internal sealed class MetalDepositProtocol : IMetalDepositProtocol
{
    public ComponentPayload Splinter(MetalDepositEntity deposit, WorldPosition point) =>
        Payload.Of(new MetalRockCrustState.Update().AddShot(new ShotCrustEvent(OffsetOf(deposit, point))));

    public IReadOnlyList<ComponentPayload> Describe(MetalDepositEntity deposit) =>
    [
        Payload.Of(new ItemHealthState.Update().SetHealth(deposit.Health)),
        Payload.Of(new MetalRockCoreState.Update().SetIsDestroyed(deposit.IsBroken)),
        Payload.Of(new MetalRockCrustState.Update()
            .SetShotPoints([.. deposit.Hits.Select(point => OffsetOf(deposit, point))])
            .SetExploded(deposit.IsBroken)),
    ];

    private static Vector3f OffsetOf(MetalDepositEntity deposit, WorldPosition point)
    {
        Vector3 offset = Vector3.Transform(point - deposit.Position, Quaternion.Inverse(deposit.Rotation));
        return new Vector3f(offset.X, offset.Y, offset.Z);
    }
}
