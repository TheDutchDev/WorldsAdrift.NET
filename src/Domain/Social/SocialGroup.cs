using WorldsAdrift.Domain.Characters;

namespace WorldsAdrift.Domain.Social;

/// <summary>Players who belong together: a crew or an alliance.</summary>
public abstract class SocialGroup(string uid, CharacterUid leader, DateTimeOffset created)
{
    public string Uid { get; } = uid;

    public DateTimeOffset Created { get; } = created;

    public CharacterUid Leader { get; protected set; } = leader;

    public abstract GroupKind Kind { get; }

    public abstract string Name { get; }

    public abstract IReadOnlyList<CharacterUid> Characters { get; }

    public bool Has(CharacterUid character) => Characters.Contains(character);

    /// <summary>Whether the character decides who joins and who has to go.</summary>
    public abstract bool IsManagedBy(CharacterUid character);

    /// <param name="pending">How many invites and applications are waiting.</param>
    internal abstract void RequireRoom(int pending);

    internal abstract void Admit(CharacterUid character, DateTimeOffset now);

    internal abstract void Dismiss(CharacterUid character);
}
