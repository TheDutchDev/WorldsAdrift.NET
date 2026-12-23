using WorldsAdrift.Domain.Characters;

namespace WorldsAdrift.Application.World.Socialising;

/// <summary>Remembers when players last used the beacon that takes them to their crew. A restart makes it ready again.</summary>
public sealed class CrewBeacon(TimeProvider clock)
{
    /// <summary>The client counts down the same time.</summary>
    private static readonly TimeSpan Cooldown = TimeSpan.FromMinutes(30);

    private readonly Dictionary<CharacterUid, DateTimeOffset> _used = [];

    public DateTimeOffset? LastUseBy(CharacterUid character) => _used.TryGetValue(character, out DateTimeOffset used) ? used : null;

    /// <summary>Returns false when it is not ready yet.</summary>
    public bool TryUse(CharacterUid character)
    {
        DateTimeOffset now = clock.GetUtcNow();
        if (LastUseBy(character) is { } last && now - last < Cooldown)
        {
            return false;
        }

        _used[character] = now;
        return true;
    }
}
