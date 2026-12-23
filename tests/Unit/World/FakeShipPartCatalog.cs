using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.Ships;

namespace WorldsAdrift.Unit.World;

internal sealed class FakeShipPartCatalog : IShipPartCatalog
{
    public IReadOnlyCollection<ShipPartType> Parts { get; } =
    [
        new ShipPartType("stool", "Stool", ShipPartKind.Seat, "StoolPrefab", "stool", Resilience: 5, "To sit on."),
        new ShipPartType("helm", "Helm", ShipPartKind.Helm, "HelmPrefab", "helm", Resilience: 15, "Steers."),
        new ShipPartType("engine", "Engine", ShipPartKind.Engine, "EnginePrefab", "engine", Resilience: 15, "Pushes."),
        new ShipPartType("core", "Core", ShipPartKind.Core, "CorePrefab", "core", Resilience: 40, "Lifts.") { Lift = 100_000 },
        new ShipPartType("sail", "Sail", ShipPartKind.Sail, "SailPrefab", "sail", Resilience: 15, "Catches wind."),
        new ShipPartType("generator", "Generator", ShipPartKind.Generator, "GeneratorPrefab", "generator", Resilience: 40, "Holds fuel."),
        new ShipPartType("reviver", "Reviver", ShipPartKind.Reviver, "ReviverPrefab", "reviver", Resilience: 34, "Revives."),
        new ShipPartType("storage", "Storage", ShipPartKind.Storage, "StoragePrefab", "storage", Resilience: 15, "Holds things.") { Storage = new InventoryGrid(4, 4) },
        new ShipPartType("stove", "Stove", ShipPartKind.Stove, "StovePrefab", "stove", Resilience: 15, "Cooks."),
        new ShipPartType("wing", "Wing", ShipPartKind.Wing, "WingPrefab", "wing", Resilience: 15, "Turns."),
        new ShipPartType("deck", "Deck", ShipPartKind.Deck, "DeckPrefab", "deck", Resilience: 15, "Carries."),
        new ShipPartType("cannon", "Cannon", ShipPartKind.Cannon, "CannonPrefab", "cannon", Resilience: 15, "Fires shells.") { Storage = new InventoryGrid(4, 2) },
        new ShipPartType("swivel", "Swivel Gun", ShipPartKind.SwivelGun, "SwivelPrefab", "swivel", Resilience: 15, "Fires pellets.") { Storage = new InventoryGrid(4, 2) },
    ];

    public ShipPartType? Find(string id) => Parts.SingleOrDefault(part => part.Id == id);
}
