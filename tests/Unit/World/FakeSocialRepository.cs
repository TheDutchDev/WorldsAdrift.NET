using WorldsAdrift.Application.Social;
using WorldsAdrift.Domain.Social;

namespace WorldsAdrift.Unit.World;

internal sealed class FakeSocialRepository : ISocialRepository
{
    public SocialRegister Load() => new([], []);

    public void Save(SocialRegister register)
    {
    }
}
