using WorldsAdrift.Domain.World.Ships;

namespace WorldsAdrift.Application.World.Shipbuilding;

/// <summary>Translates what players do with the blueprints of whole ships.</summary>
public interface IBlueprintProtocol
{
    IReadOnlyList<BlueprintRequest> Read(ComponentPayload request);

    /// <summary>The client covers the shipyard until every request is answered.</summary>
    /// <param name="names">The blueprints of the player.</param>
    /// <param name="problem">What went wrong, or null.</param>
    ComponentPayload Answer(IReadOnlyList<string> names, string? problem);

    /// <summary>The blueprint on the shipyard, with its materials.</summary>
    ComponentPayload Describe(ShipyardEntity shipyard);
}
