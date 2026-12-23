using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.Social;
using WorldsAdrift.Persistence;

namespace WorldsAdrift.Unit.Persistence;

public sealed class JsonSocialRepositoryTests : IDisposable
{
    private static readonly DateTimeOffset Now = new(2019, 7, 26, 12, 0, 0, TimeSpan.Zero);
    private static readonly CharacterUid Ayla = CharacterUid.New();
    private static readonly CharacterUid Bram = CharacterUid.New();

    private readonly string _file = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.json");

    [Fact]
    public void Crews_and_alliances_survive_a_restart()
    {
        SocialRegister register = new([], []);
        Crew crew = register.FoundCrew(Ayla, Now);
        register.Invite(Ayla, crew.Uid, Bram, "Come along", Now);
        Alliance alliance = register.FoundAlliance(Ayla, "The Cardinals", "We fly", "Meet at noon", Now);
        alliance.AddRank(Ayla, "Officer", RankPermissions.EditMembers | RankPermissions.EditGroup);
        alliance.NotePublicly(Ayla, Ayla, "Founder");
        new JsonSocialRepository(_file).Save(register);

        SocialRegister restored = new JsonSocialRepository(_file).Load();

        Assert.Equal(register.AffiliationOf(Ayla), restored.AffiliationOf(Ayla));
        Assert.Equal(register.Requests, restored.Requests);
        Alliance same = Assert.Single(restored.Alliances);
        Assert.Equal(("We fly", "Meet at noon", Ayla), (same.Description, same.MessageOfTheDay, same.Leader));
        Assert.Equal(alliance.Ranks, same.Ranks);
        Assert.Equal(alliance.Members, same.Members);
    }

    public void Dispose() => File.Delete(_file);
}
