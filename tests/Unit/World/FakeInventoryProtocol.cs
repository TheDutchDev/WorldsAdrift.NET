using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Inventories;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Unit.World;

internal sealed class FakeInventoryProtocol : IInventoryProtocol
{
    /// <summary>What the next request asks for.</summary>
    public InventoryChange Request { get; set; } = _ => false;

    public IReadOnlyList<InventoryChange> Read(ComponentPayload request) => [Request];

    public IReadOnlyList<ComponentPayload> Describe(Inventory inventory) => [DescribeContents(inventory)];

    public ComponentPayload DescribeContents(Inventory contents) => new(new ComponentId(1081), []);
}
