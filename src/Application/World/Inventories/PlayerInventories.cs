using WorldsAdrift.Application.Characters;
using WorldsAdrift.Application.Events;
using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Inventories;

public sealed class PlayerInventories(IInventoryRepository inventories, StartingKit startingKit) : IEventHandler<CharacterDeleted>
{
    public Inventory Load(Character character) => inventories.Find(character.Uid) ?? startingKit.For(character);

    /// <summary>
    /// Materials on the workbench are not part of the inventory. Nothing is saved until they are used or returned,
    /// so they are not lost when the server stops in between.
    /// </summary>
    public void Save(PlayerEntity player)
    {
        if (player.Workbench.IsEmpty && player.Using is not IWorkplace { Workbench.IsEmpty: false })
        {
            inventories.Save(player.Character.Uid, player.Inventory);
        }
    }

    public void Handle(CharacterDeleted @event) => inventories.Delete(@event.Character);
}
