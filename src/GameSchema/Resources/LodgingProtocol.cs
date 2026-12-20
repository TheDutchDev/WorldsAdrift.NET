using Bossa.Travellers.Materials;
using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Resources;
using WorldsAdrift.Domain.World.Resources;

namespace WorldsAdrift.GameSchema.Resources;

internal sealed class LodgingProtocol : ILodgingProtocol
{
    public ComponentPayload Describe(ILodged piece) => Payload.Of(new LodgeableState.Update().SetIsLodged(piece.IsLodged));
}
