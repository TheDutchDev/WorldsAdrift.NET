using WorldsAdrift.Domain.Characters;

namespace WorldsAdrift.Domain.Social;

/// <summary>All crews and alliances, and who wants to join them. A character belongs to at most one of each.</summary>
public sealed class SocialRegister(IEnumerable<SocialGroup> groups, IEnumerable<MembershipRequest> requests)
{
    private readonly Dictionary<string, SocialGroup> _groups = groups.ToDictionary(group => group.Uid);
    private readonly List<MembershipRequest> _requests = [.. requests];
    private readonly List<SocialNews> _news = [];

    public IEnumerable<Alliance> Alliances => _groups.Values.OfType<Alliance>();

    public IEnumerable<Crew> Crews => _groups.Values.OfType<Crew>();

    public IReadOnlyList<MembershipRequest> Requests => _requests;

    public Alliance? AllianceOf(CharacterUid character) => Alliances.FirstOrDefault(alliance => alliance.Has(character));

    public Crew? CrewOf(CharacterUid character) => Crews.FirstOrDefault(crew => crew.Has(character));

    public Affiliation AffiliationOf(CharacterUid character)
    {
        Crew? crew = CrewOf(character);
        Alliance? alliance = AllianceOf(character);
        return new Affiliation(crew?.Uid, crew?.Leader.Value, alliance?.Uid, alliance?.Name);
    }

    public TGroup Get<TGroup>(string uid) where TGroup : SocialGroup =>
        _groups.GetValueOrDefault(uid) as TGroup ?? throw new SocialRefusedException(SocialRefusal.UnknownGroup);

    public Alliance AllianceWithRank(string rankUid) =>
        Alliances.FirstOrDefault(alliance => alliance.Ranks.Any(rank => rank.Uid == rankUid))
            ?? throw new SocialRefusedException(SocialRefusal.UnknownGroup);

    public IEnumerable<MembershipRequest> RequestsFor(CharacterUid character) => _requests.Where(request => request.Character == character);

    public IEnumerable<MembershipRequest> RequestsFor(SocialGroup group) => _requests.Where(request => request.GroupUid == group.Uid);

    /// <summary>Returns what happened since the last time.</summary>
    public IReadOnlyList<SocialNews> TakeNews()
    {
        List<SocialNews> news = [.. _news];
        _news.Clear();
        return news;
    }

    public Crew FoundCrew(CharacterUid leader, DateTimeOffset now)
    {
        RequireFree(leader, GroupKind.Crew);
        return Found(new Crew(Guid.NewGuid().ToString(), leader, now, [new CrewMember(leader, now)]));
    }

    public Alliance FoundAlliance(CharacterUid leader, string name, string description, string messageOfTheDay, DateTimeOffset now)
    {
        RequireFree(leader, GroupKind.Alliance);
        Alliance alliance = new(name, leader, now) { Description = description, MessageOfTheDay = messageOfTheDay };
        return Alliances.Any(other => string.Equals(other.Name, alliance.Name, StringComparison.OrdinalIgnoreCase))
            ? throw new SocialRefusedException(SocialRefusal.NameTaken)
            : Found(alliance);
    }

    public MembershipRequest Invite(CharacterUid by, string groupUid, CharacterUid character, string message, DateTimeOffset now)
    {
        SocialGroup group = Get<SocialGroup>(groupUid);
        RequireManager(group, by);
        if (character == by)
        {
            throw new SocialRefusedException(SocialRefusal.OwnInvite);
        }

        MembershipRequest request = Ask(group, character, by, message, now);
        Tell(NewsKind.InviteCreated, group, [character], request);
        return request;
    }

    public MembershipRequest Apply(CharacterUid character, string allianceUid, string message, DateTimeOffset now)
    {
        Alliance alliance = Get<Alliance>(allianceUid);
        MembershipRequest request = Ask(alliance, character, inviter: null, message, now);
        Tell(NewsKind.ApplicationCreated, alliance, [alliance.Leader], request);
        return request;
    }

    /// <summary>An invite is accepted by who was invited, an application by who manages the alliance.</summary>
    public void Accept(CharacterUid by, string requestUid, DateTimeOffset now)
    {
        (MembershipRequest request, SocialGroup group) = Answer(by, requestUid);
        RequireFree(request.Character, group.Kind);
        group.RequireRoom(pending: 0);
        IReadOnlyList<CharacterUid> others = [.. group.Characters.Where(member => member != request.Sender)];
        group.Admit(request.Character, now);
        _requests.RemoveAll(other => other.Character == request.Character && other.Kind == request.Kind);
        Tell(request.IsApplication ? NewsKind.ApplicationAccepted : NewsKind.InviteAccepted, group, [request.Sender], request);
        Tell(NewsKind.Change, group, others);
    }

    public void Reject(CharacterUid by, string requestUid)
    {
        (MembershipRequest request, SocialGroup group) = Answer(by, requestUid);
        _requests.Remove(request);
        Tell(request.IsApplication ? NewsKind.ApplicationRejected : NewsKind.InviteRejected, group, [request.Sender], request);
    }

    /// <summary>Takes back an invite or application.</summary>
    public void Cancel(CharacterUid by, string requestUid)
    {
        (MembershipRequest request, SocialGroup group) = Find(requestUid);
        if (request.Sender != by)
        {
            RequireManager(group, by);
        }

        _requests.Remove(request);
        Tell(request.IsApplication ? NewsKind.ApplicationCancelled : NewsKind.InviteCancelled, group, [request.Character], request);
    }

    /// <summary>Makes a member leave, by choice or not. The leader has to disband the group instead.</summary>
    public void Remove(CharacterUid by, string groupUid, CharacterUid character)
    {
        SocialGroup group = Get<SocialGroup>(groupUid);
        if (by != character)
        {
            RequireManager(group, by);
        }

        if (character == group.Leader || !group.Has(character))
        {
            throw new SocialRefusedException(SocialRefusal.NotAllowed);
        }

        Dismiss(group, character);
    }

    public void Disband(CharacterUid by, string groupUid)
    {
        SocialGroup group = Get<SocialGroup>(groupUid);
        if (by != group.Leader)
        {
            throw new SocialRefusedException(SocialRefusal.NotAllowed);
        }

        Disband(group);
    }

    /// <summary>Tells the members that something about their alliance is different.</summary>
    public void AnnounceChange(Alliance alliance, CharacterUid by) =>
        Tell(NewsKind.Change, alliance, [.. alliance.Characters.Where(character => character != by)]);

    /// <summary>For a character who no longer exists.</summary>
    public void Forget(CharacterUid character)
    {
        _requests.RemoveAll(request => request.Character == character || request.Inviter == character);
        foreach (SocialGroup group in _groups.Values.Where(group => group.Has(character)).ToList())
        {
            if (group.Characters.Count == 1 || (group is Crew && group.Leader == character))
            {
                Disband(group);
            }
            else
            {
                Dismiss(group, character);
            }
        }
    }

    private TGroup Found<TGroup>(TGroup group) where TGroup : SocialGroup
    {
        _groups.Add(group.Uid, group);
        _requests.RemoveAll(request => request.Character == group.Leader && request.Kind == group.Kind);
        Tell(NewsKind.Creation, group, [group.Leader]);
        return group;
    }

    private MembershipRequest Ask(SocialGroup group, CharacterUid character, CharacterUid? inviter, string message, DateTimeOffset now)
    {
        RequireFree(character, group.Kind);
        if (RequestsFor(group).Any(request => request.Character == character))
        {
            throw new SocialRefusedException(SocialRefusal.AlreadyInvited);
        }

        group.RequireRoom(RequestsFor(group).Count(request => request.IsApplication == inviter is null));
        MembershipRequest asked = new(Guid.NewGuid().ToString(), group.Kind, group.Uid, character, inviter, message, now);
        _requests.Add(asked);
        return asked;
    }

    private (MembershipRequest Request, SocialGroup Group) Answer(CharacterUid by, string requestUid)
    {
        (MembershipRequest request, SocialGroup group) = Find(requestUid);
        if (request.IsApplication)
        {
            RequireManager(group, by);
        }
        else if (request.Character != by)
        {
            throw new SocialRefusedException(SocialRefusal.NotAllowed);
        }

        return (request, group);
    }

    private (MembershipRequest Request, SocialGroup Group) Find(string requestUid)
    {
        MembershipRequest request = _requests.Find(request => request.Uid == requestUid)
            ?? throw new SocialRefusedException(SocialRefusal.UnknownInvite);
        return (request, Get<SocialGroup>(request.GroupUid));
    }

    private void Dismiss(SocialGroup group, CharacterUid character)
    {
        group.Dismiss(character);
        _news.Add(new SocialNews(NewsKind.PlayerRemoved, group, [character]) { Removed = character });
        Tell(NewsKind.Change, group, group.Characters);
    }

    private void Disband(SocialGroup group)
    {
        _groups.Remove(group.Uid);
        _requests.RemoveAll(request => request.GroupUid == group.Uid);
        Tell(NewsKind.Deletion, group, group.Characters);
    }

    private void RequireFree(CharacterUid character, GroupKind kind)
    {
        if (kind == GroupKind.Crew && CrewOf(character) is not null)
        {
            throw new SocialRefusedException(SocialRefusal.AlreadyInCrew);
        }

        if (kind == GroupKind.Alliance && AllianceOf(character) is not null)
        {
            throw new SocialRefusedException(SocialRefusal.AlreadyInAlliance);
        }
    }

    private static void RequireManager(SocialGroup group, CharacterUid character)
    {
        if (!group.IsManagedBy(character))
        {
            throw new SocialRefusedException(SocialRefusal.NotAllowed);
        }
    }

    private void Tell(NewsKind kind, SocialGroup group, IReadOnlyList<CharacterUid> recipients, MembershipRequest? request = null) =>
        _news.Add(new SocialNews(kind, group, recipients) { Request = request });
}
