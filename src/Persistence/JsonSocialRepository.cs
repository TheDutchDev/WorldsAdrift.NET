using WorldsAdrift.Application.Social;
using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.Social;

namespace WorldsAdrift.Persistence;

public sealed class JsonSocialRepository(string file) : ISocialRepository
{
    private const string OnlyRecord = "social";

    private readonly JsonFile<SocialRecord> _file = new(file);

    public SocialRegister Load() => _file.Records.GetValueOrDefault(OnlyRecord)?.ToRegister() ?? new SocialRegister([], []);

    public void Save(SocialRegister register)
    {
        _file.Records[OnlyRecord] = SocialRecord.From(register);
        _file.Save();
    }
}
