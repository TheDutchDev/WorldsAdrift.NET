using WorldsAdrift.Domain.Social;

namespace WorldsAdrift.Application.Social;

public interface ISocialRepository
{
    SocialRegister Load();

    void Save(SocialRegister register);
}
