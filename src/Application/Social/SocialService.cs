using WorldsAdrift.Application.Events;
using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.Social;

namespace WorldsAdrift.Application.Social;

/// <summary>Keeps the crews and alliances. Requests come from many threads, so they are handled one at a time.</summary>
public sealed class SocialService(ISocialRepository repository, IEventBus events)
{
    private readonly Lock _gate = new();
    private readonly SocialRegister _register = repository.Load();

    public Affiliation AffiliationOf(CharacterUid character) => Read(register => register.AffiliationOf(character));

    /// <param name="read">Must not return anything that still changes.</param>
    public TAnswer Read<TAnswer>(Func<SocialRegister, TAnswer> read)
    {
        lock (_gate)
        {
            return read(_register);
        }
    }

    /// <summary>Saves what the change does and tells everyone about it.</summary>
    public TAnswer Change<TAnswer>(Func<SocialRegister, TAnswer> change)
    {
        TAnswer answer;
        IReadOnlyList<SocialNews> news;
        lock (_gate)
        {
            answer = change(_register);
            news = _register.TakeNews();
            repository.Save(_register);
        }

        foreach (SocialNews item in news)
        {
            events.Publish(item);
        }

        return answer;
    }
}
