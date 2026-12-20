using WorldsAdrift.Domain.Items;

namespace WorldsAdrift.Unit.World;

internal sealed class FakeLootCatalog : ILootCatalog
{
    public IReadOnlyList<LootEntry> Entries { get; } =
    [
        new LootEntry("Metal", Minimum: 10, Maximum: 20, Weight: 3),
        new LootEntry("oak", Minimum: 5, Maximum: 5, Weight: 1),
        new LootEntry("torch", Minimum: 1, Maximum: 1, Weight: 1),
    ];
}
