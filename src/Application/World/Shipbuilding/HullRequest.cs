using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Shipbuilding;

/// <summary>What a player wants to do with a hull on a shipyard.</summary>
/// <param name="Shipyard">Where it happens.</param>
/// <param name="Number">The client's number for the request, or null when it does not expect an answer.</param>
/// <param name="Change">What has to happen.</param>
public sealed record HullRequest(EntityId Shipyard, int? Number, HullChange Change);
