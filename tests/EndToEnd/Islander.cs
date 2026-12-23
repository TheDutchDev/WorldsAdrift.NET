using Bossa.Travellers.Interact;
using Bossa.Travellers.Inventory;
using Bossa.Travellers.Items;
using Bossa.Travellers.Player;
using Improbable;
using Improbable.Corelib.Math;
using Improbable.Corelibrary.Transforms;
using Improbable.Math;

namespace WorldsAdrift.EndToEnd;

/// <summary>Does what players often do, through the components of their own entity.</summary>
public sealed class Islander
{
    private const int HotBarSlot = 5;

    private readonly WorldClient _client;

    public Islander(WorldClient client)
    {
        _client = client;
        Entity = client.WaitForEntity("Traveller");
        client.WaitForAuthority<ItemPlacingState>(Entity);
    }

    public EntityId Entity { get; }

    /// <param name="parent">What it is put on, or null when that does not matter.</param>
    /// <param name="position">Where it is put, or null when that does not matter.</param>
    public EntityId Place(string itemType, string prefab, EntityId? parent = null, Coordinates? position = null)
    {
        int item = ItemsIn(Entity).Single(item => item.itemTypeId == itemType).itemId;
        EntityId[] before = [.. EntitiesOf(prefab)];
        string? offered = null;
        _client.OnUpdate<ItemPlacementAgentState>(update =>
            offered ??= ((ItemPlacementAgentState.Update)update).startPlacingItemEvent.FirstOrDefault().placingPrefab);
        _client.Send(Entity, new InventoryModificationState.Update().AddAssignToHotBar(new AssignToHotBar(item, HotBarSlot, false)));
        _client.Send(Entity, new InteractAgentState.Update().SetSelectedHotbar(HotBarSlot));
        _client.WaitUntil(() => offered is not null, "the offer to place the item");
        Assert.Equal(prefab, offered);

        _client.Send(Entity, new ItemPlacingState.Update().AddPlaceItemEvent(new PlaceItemEvent(
            item, parent ?? Entity, position ?? new Coordinates(1, 2, 3), new Vector3f(0, 0, 0), Quaternion.Identity, Quaternion.Identity, Entity, "Island")));
        _client.WaitUntil(() => EntitiesOf(prefab).Except(before).Any(), "the placed item");
        _client.WaitUntil(() => ItemsIn(Entity).All(carried => carried.itemId != item), "the item to leave the inventory");
        return EntitiesOf(prefab).Except(before).Single();
    }

    public void Hold(string itemType)
    {
        int item = ItemsIn(Entity).Single(item => item.itemTypeId == itemType).itemId;
        _client.Send(Entity, new InventoryModificationState.Update().AddAssignToHotBar(new AssignToHotBar(item, HotBarSlot, false)));
        _client.Send(Entity, new InteractAgentState.Update().SetSelectedHotbar(HotBarSlot));
    }

    public void StandBy(EntityId entity)
    {
        _client.WaitForAuthority<TransformState>(Entity);
        _client.Send(Entity, new TransformState.Update().SetLocalPosition(
            ((TransformState.Data)_client.WaitForComponent<TransformState>(entity)).Value.localPosition));
    }

    /// <param name="staysThere">Whether it is something that one player uses at a time.</param>
    public void Open(EntityId place, bool staysThere = true)
    {
        _client.Send(Entity, new InteractAgentState.Update().AddInteractWithObject(new InteractWithObject(place, InteractVerb.Default)));
        if (staysThere)
        {
            _client.WaitUntil(() => UseOf(place).inUseBy == Entity, "the player to use it");
        }
    }

    public InteractiveStateData UseOf(EntityId entity) =>
        ((InteractiveState.Data)_client.WaitForComponent<InteractiveState>(entity)).Value;

    public IEnumerable<ScalaSlottedInventoryItem> ItemsIn(EntityId owner) =>
        ((InventoryState.Data)_client.WaitForComponent<InventoryState>(owner)).Value.inventoryList;

    private IEnumerable<EntityId> EntitiesOf(string prefab) =>
        _client.Prefabs.Where(entity => entity.Value == prefab).Select(entity => entity.Key);
}
