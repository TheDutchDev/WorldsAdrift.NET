using WorldsAdrift.Domain.Social;

namespace WorldsAdrift.Application.World.Events;

/// <summary>Something happened to a crew or alliance, and the world has to know.</summary>
public sealed record NewsArrived(SocialNews News);
