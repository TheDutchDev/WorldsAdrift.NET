using WorldsAdrift.Domain.Ships;

namespace WorldsAdrift.Unit.World;

internal sealed class FakeShipPartCatalog : IShipPartCatalog
{
    public IReadOnlyCollection<ShipPartType> Parts { get; } =
    [
        new ShipPartType("helm", "Helm", ShipPartKind.Helm, "HelmPrefab", "helm", Resilience: 15, "Steers."),
        new ShipPartType("engine", "Engine", ShipPartKind.Engine, "EnginePrefab", "engine", Resilience: 15, "Pushes."),
        new ShipPartType("core", "Core", ShipPartKind.Core, "CorePrefab", "core", Resilience: 40, "Lifts.") { Lift = 100_000 },
        new ShipPartType("sail", "Sail", ShipPartKind.Sail, "SailPrefab", "sail", Resilience: 15, "Catches wind."),
        new ShipPartType("generator", "Generator", ShipPartKind.Generator, "GeneratorPrefab", "generator", Resilience: 40, "Holds fuel."),
        new ShipPartType("wing", "Wing", ShipPartKind.Wing, "WingPrefab", "wing", Resilience: 15, "Turns."),
        new ShipPartType("deck", "Deck", ShipPartKind.Deck, "DeckPrefab", "deck", Resilience: 15, "Carries."),
    ];

    public ShipPartType? Find(string id) => Parts.SingleOrDefault(part => part.Id == id);
}
