using WorldsAdrift.Domain.Characters;

namespace WorldsAdrift.Application.World.Surviving;

/// <summary>Limits how often players can come back on a random island. A restart makes all of them possible again.</summary>
public sealed class FarRevivals(TimeProvider clock)
{
    private const int MostPerPeriod = 2;

    private static readonly TimeSpan Period = TimeSpan.FromDays(1);

    private readonly Dictionary<CharacterUid, List<DateTimeOffset>> _used = [];

    public int LeftFor(CharacterUid character) => MostPerPeriod - RecentOf(character).Count;

    /// <summary>When there is one again, or null when there still is one.</summary>
    public DateTimeOffset? NextFor(CharacterUid character) => LeftFor(character) > 0 ? null : RecentOf(character)[0] + Period;

    /// <summary>Returns false when there is none left.</summary>
    public bool TryUse(CharacterUid character)
    {
        if (LeftFor(character) <= 0)
        {
            return false;
        }

        RecentOf(character).Add(clock.GetUtcNow());
        return true;
    }

    private List<DateTimeOffset> RecentOf(CharacterUid character)
    {
        if (!_used.TryGetValue(character, out List<DateTimeOffset>? used))
        {
            _used[character] = used = [];
        }

        used.RemoveAll(time => clock.GetUtcNow() - time >= Period);
        return used;
    }
}
