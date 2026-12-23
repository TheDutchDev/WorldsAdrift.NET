using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Inventories;
using WorldsAdrift.Application.World.Knowing;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Unit.World;

internal sealed class FakeInventoryProtocol : IInventoryProtocol
{
    /// <summary>What the next request asks for.</summary>
    public InventoryChange Request { get; set; } = _ => false;

    public IReadOnlyList<InventoryChange> Read(ComponentPayload request) => [Request];

    /// <summary>What the next request wants to learn.</summary>
    public ItemReference? Learned { get; set; }

    /// <summary>What the next request wants to take apart.</summary>
    public ItemReference? Scrapped { get; set; }

    public IReadOnlyList<ItemReference> ReadLearning(ComponentPayload request) => Learned is { } item ? [item] : [];

    public IReadOnlyList<ItemReference> ReadScrapping(ComponentPayload request) => Scrapped is { } item ? [item] : [];

    /// <summary>What the next request wants to do with a cipher.</summary>
    public CipherChange? Cipher { get; set; }

    public IReadOnlyList<CipherChange> ReadCiphers(ComponentPayload request) => Cipher is { } change ? [change] : [];

    public IReadOnlyList<ComponentPayload> Describe(Inventory inventory) => [DescribeContents(inventory)];

    public ComponentPayload DescribeContents(Inventory contents) => new(new ComponentId(1081), []);
}
