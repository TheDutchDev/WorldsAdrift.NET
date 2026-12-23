using WorldsAdrift.Domain.Characters;

namespace WorldsAdrift.Domain.Social;

/// <summary>Up to six players who sail together.</summary>
public sealed class Crew(string uid, CharacterUid leader, DateTimeOffset created, IEnumerable<CrewMember> members)
    : SocialGroup(uid, leader, created)
{
    /// <summary>The client has room for the leader and five others.</summary>
    public const int Capacity = 6;

    private readonly List<CrewMember> _members = [.. members];

    public override GroupKind Kind => GroupKind.Crew;

    /// <summary>Crews have no name that anyone sees. The original used the leader's id.</summary>
    public override string Name => Leader.Value;

    public IReadOnlyList<CrewMember> Members => _members;

    public override IReadOnlyList<CharacterUid> Characters => [.. _members.Select(member => member.Character)];

    public override bool IsManagedBy(CharacterUid character) => character == Leader;

    /// <summary>Who is invited takes a place too, because the client shows invites between the members.</summary>
    internal override void RequireRoom(int pending)
    {
        if (_members.Count + pending >= Capacity)
        {
            throw new SocialRefusedException(SocialRefusal.CrewFull);
        }
    }

    internal override void Admit(CharacterUid character, DateTimeOffset now) => _members.Add(new CrewMember(character, now));

    internal override void Dismiss(CharacterUid character) => _members.RemoveAll(member => member.Character == character);
}
