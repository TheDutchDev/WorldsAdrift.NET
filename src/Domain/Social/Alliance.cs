using WorldsAdrift.Domain.Characters;

namespace WorldsAdrift.Domain.Social;

/// <summary>A large group of players with a name and ranks.</summary>
public sealed class Alliance : SocialGroup
{
    public const int Capacity = 250;

    /// <summary>How many invites and how many applications can wait at the same time.</summary>
    public const int MostRequests = 25;

    private const int ShortestName = 4;
    private const int LongestName = 35;

    private readonly List<AllianceMember> _members;
    private readonly List<Rank> _ranks;

    /// <summary>Restores an alliance.</summary>
    public Alliance(
        string uid, string name, CharacterUid leader, DateTimeOffset created, IEnumerable<AllianceMember> members, IEnumerable<Rank> ranks)
        : base(uid, leader, created)
    {
        Name = name;
        _members = [.. members];
        _ranks = [.. ranks];
    }

    /// <summary>Founds an alliance.</summary>
    internal Alliance(string name, CharacterUid leader, DateTimeOffset now)
        : this(
            NewUid(), RequireName(name), leader, now, members: [],
            ranks: [new Rank(NewUid(), RankKind.Leader, "Leader", RankPermissions.All), new Rank(NewUid(), RankKind.Newcomer, "Member", RankPermissions.None)])
    {
        _members.Add(new AllianceMember(leader, now, RankOf(RankKind.Leader).Uid));
    }

    public override GroupKind Kind => GroupKind.Alliance;

    public override string Name { get; }

    public string Description { get; set; } = string.Empty;

    public string MessageOfTheDay { get; set; } = string.Empty;

    public IReadOnlyList<AllianceMember> Members => _members;

    public IReadOnlyList<Rank> Ranks => _ranks;

    public override IReadOnlyList<CharacterUid> Characters => [.. _members.Select(member => member.Character)];

    public override bool IsManagedBy(CharacterUid character) => Allows(character, RankPermissions.EditMembers);

    public AllianceMember MemberOf(CharacterUid character) =>
        _members.Find(member => member.Character == character) ?? throw new SocialRefusedException(SocialRefusal.NotAllowed);

    /// <summary>Changes the texts. Clients send both when one changes.</summary>
    public void Describe(CharacterUid by, string description, string messageOfTheDay)
    {
        if (description != Description)
        {
            Require(by, RankPermissions.EditGroup);
            Description = description;
        }

        if (messageOfTheDay != MessageOfTheDay)
        {
            Require(by, RankPermissions.EditMessageOfTheDay | RankPermissions.LeaderChat);
            MessageOfTheDay = messageOfTheDay;
        }
    }

    public Rank AddRank(CharacterUid by, string name, RankPermissions permissions)
    {
        Require(by, RankPermissions.EditRanks);
        Rank rank = new(NewUid(), RankKind.Custom, RequireNewRankName(name, null), permissions);
        _ranks.Add(rank);
        return rank;
    }

    public Rank ChangeRank(CharacterUid by, string uid, string name, RankPermissions permissions)
    {
        Rank old = RequireEditable(by, uid);
        Rank changed = old with { Name = RequireNewRankName(name, old), Permissions = permissions };
        _ranks[_ranks.IndexOf(old)] = changed;
        return changed;
    }

    /// <summary>Who had the rank becomes a newcomer again.</summary>
    public void RemoveRank(CharacterUid by, string uid)
    {
        _ranks.Remove(RequireEditable(by, uid));
        string newcomer = RankOf(RankKind.Newcomer).Uid;
        foreach (AllianceMember member in _members.Where(member => member.RankUid == uid).ToList())
        {
            Replace(member with { RankUid = newcomer });
        }
    }

    /// <summary>Giving away the leader's rank makes the other the leader.</summary>
    public AllianceMember Promote(CharacterUid by, CharacterUid character, string rankUid)
    {
        Rank rank = Find(rankUid);
        AllianceMember member = MemberOf(character);
        if (rank.Kind == RankKind.Leader)
        {
            RequireLeader(by);
            Lead(character);
            return MemberOf(character);
        }

        Require(by, RankPermissions.EditMembers);
        if (character == Leader)
        {
            throw new SocialRefusedException(SocialRefusal.FixedRank);
        }

        return Replace(member with { RankUid = rankUid });
    }

    public AllianceMember NotePublicly(CharacterUid by, CharacterUid character, string note)
    {
        Require(by, RankPermissions.EditMembers | RankPermissions.EditOfficerNote);
        return Replace(MemberOf(character) with { PublicNote = note });
    }

    public AllianceMember NoteForOfficers(CharacterUid by, CharacterUid character, string note)
    {
        Require(by, RankPermissions.EditOfficerNote);
        return Replace(MemberOf(character) with { OfficerNote = note });
    }

    public bool Allows(CharacterUid character, RankPermissions permission) =>
        _members.Find(member => member.Character == character) is { } member && Find(member.RankUid).Allows(permission);

    internal override void RequireRoom(int pending)
    {
        if (_members.Count >= Capacity)
        {
            throw new SocialRefusedException(SocialRefusal.AllianceFull);
        }

        if (pending >= MostRequests)
        {
            throw new SocialRefusedException(SocialRefusal.TooManyInvites);
        }
    }

    internal override void Admit(CharacterUid character, DateTimeOffset now) =>
        _members.Add(new AllianceMember(character, now, RankOf(RankKind.Newcomer).Uid));

    /// <summary>When the leader is gone, whoever has been there longest takes over.</summary>
    internal override void Dismiss(CharacterUid character)
    {
        if (character == Leader && _members.Where(member => member.Character != character).MinBy(member => member.Joined) is { } heir)
        {
            Lead(heir.Character);
        }

        _members.RemoveAll(member => member.Character == character);
    }

    private static string NewUid() => Guid.NewGuid().ToString();

    private static string RequireName(string name) =>
        name.Trim() is { Length: >= ShortestName and <= LongestName } valid ? valid : throw new SocialRefusedException(SocialRefusal.InvalidName);

    /// <summary>The client tells ranks apart by their names.</summary>
    private string RequireNewRankName(string name, Rank? changed) =>
        name.Trim() is { Length: > 0 } valid && !_ranks.Exists(rank => rank != changed && rank.Name == valid)
            ? valid
            : throw new SocialRefusedException(SocialRefusal.InvalidName);

    private void Lead(CharacterUid character)
    {
        Replace(MemberOf(Leader) with { RankUid = RankOf(RankKind.Newcomer).Uid });
        Replace(MemberOf(character) with { RankUid = RankOf(RankKind.Leader).Uid });
        Leader = character;
    }

    private Rank Find(string uid) => _ranks.Find(rank => rank.Uid == uid) ?? throw new SocialRefusedException(SocialRefusal.UnknownGroup);

    private Rank RankOf(RankKind kind) => _ranks.First(rank => rank.Kind == kind);

    private Rank RequireEditable(CharacterUid by, string uid)
    {
        Require(by, RankPermissions.EditRanks);
        Rank rank = Find(uid);
        return rank.IsEditable ? rank : throw new SocialRefusedException(SocialRefusal.FixedRank);
    }

    /// <summary>One of the permissions is enough.</summary>
    private void Require(CharacterUid character, RankPermissions permissions)
    {
        if (!Allows(character, permissions))
        {
            throw new SocialRefusedException(SocialRefusal.NotAllowed);
        }
    }

    private void RequireLeader(CharacterUid character)
    {
        if (character != Leader)
        {
            throw new SocialRefusedException(SocialRefusal.NotAllowed);
        }
    }

    private AllianceMember Replace(AllianceMember member)
    {
        _members[_members.FindIndex(old => old.Character == member.Character)] = member;
        return member;
    }
}
