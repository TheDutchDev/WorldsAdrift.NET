namespace WorldsAdrift.Domain.Characters;

public sealed class Character(CharacterUid uid, string? name = null, CharacterDetails? details = null)
{
    public CharacterUid Uid { get; } = uid;

    public string? Name { get; private set; } = details?.Name ?? name;

    public CharacterDetails? Details { get; private set; } = details;

    /// <summary>A reserved slot stays unfinished until the player saves its appearance.</summary>
    public bool IsComplete => Details is not null;

    internal void ReserveName(string name) => Name = name;

    internal void Complete(CharacterDetails details)
    {
        Details = details;
        Name = details.Name;
    }
}
