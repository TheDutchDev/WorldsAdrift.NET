using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.Social;

namespace WorldsAdrift.Persistence;

/// <param name="Uid">Identifies the crew.</param>
/// <param name="Leader">The character who leads it.</param>
/// <param name="Created">When it was founded.</param>
/// <param name="Members">When each character joined.</param>
internal sealed record CrewRecord(string Uid, string Leader, DateTimeOffset Created, IReadOnlyDictionary<string, DateTimeOffset> Members)
{
    public static CrewRecord From(Crew crew) => new(
        crew.Uid, crew.Leader.Value, crew.Created, crew.Members.ToDictionary(member => member.Character.Value, member => member.Joined));

    public Crew ToCrew() => new(
        Uid, new CharacterUid(Leader), Created, Members.Select(member => new CrewMember(new CharacterUid(member.Key), member.Value)));
}
