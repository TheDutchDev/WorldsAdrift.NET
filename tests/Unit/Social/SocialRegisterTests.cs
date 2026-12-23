using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.Social;

namespace WorldsAdrift.Unit.Social;

public sealed class SocialRegisterTests
{
    private static readonly DateTimeOffset Now = new(2019, 7, 26, 12, 0, 0, TimeSpan.Zero);

    private static readonly CharacterUid Ayla = new("ayla");
    private static readonly CharacterUid Bram = new("bram");
    private static readonly CharacterUid Cato = new("cato");

    private readonly SocialRegister _register = new([], []);

    [Fact]
    public void Who_accepts_an_invite_belongs_to_the_crew()
    {
        Crew crew = _register.FoundCrew(Ayla, Now);
        MembershipRequest invite = _register.Invite(Ayla, crew.Uid, Bram, "", Now);

        _register.Accept(Bram, invite.Uid, Now);

        Assert.Equal(crew, _register.CrewOf(Bram));
        Assert.Empty(_register.Requests);
        Assert.True(_register.AffiliationOf(Ayla).SharesCrewWith(_register.AffiliationOf(Bram)));
    }

    [Fact]
    public void An_invite_can_only_be_accepted_by_who_was_invited()
    {
        Crew crew = _register.FoundCrew(Ayla, Now);
        MembershipRequest invite = _register.Invite(Ayla, crew.Uid, Bram, "", Now);

        Refused(SocialRefusal.NotAllowed, () => _register.Accept(Cato, invite.Uid, Now));
    }

    [Fact]
    public void Invites_take_a_place_in_the_crew()
    {
        Crew crew = _register.FoundCrew(Ayla, Now);
        for (int i = 1; i < Crew.Capacity; i++)
        {
            _register.Invite(Ayla, crew.Uid, new CharacterUid($"friend {i}"), "", Now);
        }

        Refused(SocialRefusal.CrewFull, () => _register.Invite(Ayla, crew.Uid, Bram, "", Now));
    }

    [Fact]
    public void Nobody_is_in_two_crews()
    {
        Crew crew = _register.FoundCrew(Ayla, Now);
        _register.FoundCrew(Bram, Now);

        Refused(SocialRefusal.AlreadyInCrew, () => _register.Invite(Ayla, crew.Uid, Bram, "", Now));
        Refused(SocialRefusal.AlreadyInCrew, () => _register.FoundCrew(Ayla, Now));
    }

    [Fact]
    public void The_same_player_is_not_invited_twice()
    {
        Crew crew = _register.FoundCrew(Ayla, Now);
        _register.Invite(Ayla, crew.Uid, Bram, "", Now);

        Refused(SocialRefusal.AlreadyInvited, () => _register.Invite(Ayla, crew.Uid, Bram, "", Now));
        Refused(SocialRefusal.OwnInvite, () => _register.Invite(Ayla, crew.Uid, Ayla, "", Now));
    }

    [Fact]
    public void Only_the_leader_sends_someone_away_and_disbands()
    {
        Crew crew = CrewOf(Ayla, Bram, Cato);

        Refused(SocialRefusal.NotAllowed, () => _register.Remove(Bram, crew.Uid, Cato));
        Refused(SocialRefusal.NotAllowed, () => _register.Disband(Bram, crew.Uid));

        _register.Remove(Ayla, crew.Uid, Cato);
        _register.Disband(Ayla, crew.Uid);
        Assert.Null(_register.CrewOf(Cato));
        Assert.Null(_register.CrewOf(Bram));
    }

    [Theory]
    [InlineData("abc", SocialRefusal.InvalidName)]
    [InlineData("The Cardinals", SocialRefusal.NameTaken)]
    [InlineData("the cardinals ", SocialRefusal.NameTaken)]
    public void Alliances_need_a_name_of_their_own(string name, SocialRefusal reason)
    {
        _register.FoundAlliance(Ayla, "The Cardinals", "", "", Now);

        Refused(reason, () => _register.FoundAlliance(Bram, name, "", "", Now));
    }

    [Fact]
    public void An_application_is_accepted_by_who_manages_the_members()
    {
        Alliance alliance = _register.FoundAlliance(Ayla, "The Cardinals", "", "", Now);
        MembershipRequest application = _register.Apply(Bram, alliance.Uid, "Hello", Now);

        Refused(SocialRefusal.NotAllowed, () => _register.Accept(Bram, application.Uid, Now));
        _register.Accept(Ayla, application.Uid, Now);

        Assert.Equal("The Cardinals", _register.AffiliationOf(Bram).AllianceName);
        Assert.Equal(RankKind.Newcomer, alliance.Ranks.Single(rank => rank.Uid == alliance.MemberOf(Bram).RankUid).Kind);
    }

    [Fact]
    public void A_rank_decides_what_its_members_may_do()
    {
        Alliance alliance = AllianceOf(Ayla, Bram);
        Refused(SocialRefusal.NotAllowed, () => _register.Invite(Bram, alliance.Uid, Cato, "", Now));

        Rank officer = alliance.AddRank(Ayla, "Officer", RankPermissions.EditMembers);
        alliance.Promote(Ayla, Bram, officer.Uid);

        _register.Invite(Bram, alliance.Uid, Cato, "", Now);
        Refused(SocialRefusal.NotAllowed, () => alliance.Describe(Bram, "New", ""));
    }

    [Fact]
    public void Who_had_a_rank_that_is_gone_is_a_newcomer_again()
    {
        Alliance alliance = AllianceOf(Ayla, Bram);
        string newcomer = alliance.MemberOf(Bram).RankUid;
        Rank officer = alliance.AddRank(Ayla, "Officer", RankPermissions.All);
        alliance.Promote(Ayla, Bram, officer.Uid);

        alliance.RemoveRank(Ayla, officer.Uid);

        Assert.Equal(newcomer, alliance.MemberOf(Bram).RankUid);
        Refused(SocialRefusal.FixedRank, () => alliance.RemoveRank(Ayla, newcomer));
    }

    [Fact]
    public void Giving_away_the_rank_of_the_leader_makes_the_other_the_leader()
    {
        Alliance alliance = AllianceOf(Ayla, Bram);
        string leader = alliance.MemberOf(Ayla).RankUid;

        alliance.Promote(Ayla, Bram, leader);

        Assert.Equal(Bram, alliance.Leader);
        Assert.False(alliance.IsManagedBy(Ayla));
        Assert.True(alliance.IsManagedBy(Bram));
    }

    [Fact]
    public void An_alliance_goes_on_without_a_leader_whose_character_is_deleted()
    {
        Alliance alliance = AllianceOf(Ayla, Bram);

        _register.Forget(Ayla);
        Assert.Equal(Bram, alliance.Leader);

        _register.Forget(Bram);
        Assert.Empty(_register.Alliances);
    }

    [Fact]
    public void News_reaches_who_it_concerns()
    {
        Crew crew = CrewOf(Ayla, Bram);
        _register.TakeNews();

        MembershipRequest invite = _register.Invite(Ayla, crew.Uid, Cato, "", Now);
        _register.Accept(Cato, invite.Uid, Now);
        _register.Remove(Cato, crew.Uid, Cato);

        Assert.Equal(
            [
                "InviteCreated cato", "InviteAccepted ayla", "Change bram", "PlayerRemoved cato", "Change ayla,bram",
            ],
            _register.TakeNews().Select(news => $"{news.Kind} {string.Join(',', news.Recipients.Select(recipient => recipient.Value))}"));
    }

    private static void Refused(SocialRefusal reason, Action attempt) =>
        Assert.Equal(reason, Assert.Throws<SocialRefusedException>(attempt).Reason);

    private Crew CrewOf(CharacterUid leader, params CharacterUid[] others)
    {
        Crew crew = _register.FoundCrew(leader, Now);
        Admit(crew, others);
        return crew;
    }

    private Alliance AllianceOf(CharacterUid leader, params CharacterUid[] others)
    {
        Alliance alliance = _register.FoundAlliance(leader, "The Cardinals", "", "", Now);
        Admit(alliance, others);
        return alliance;
    }

    private void Admit(SocialGroup group, CharacterUid[] others)
    {
        foreach (CharacterUid other in others)
        {
            _register.Accept(other, _register.Invite(group.Leader, group.Uid, other, "", Now).Uid, Now);
        }
    }
}
