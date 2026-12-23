using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Domain.Social;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>Crews and alliances change outside the world, on other threads.</summary>
public sealed class PassOnNews(IWorldEventQueue queue) : IEventHandler<SocialNews>
{
    public void Handle(SocialNews @event) => queue.Enqueue(new NewsArrived(@event));
}
