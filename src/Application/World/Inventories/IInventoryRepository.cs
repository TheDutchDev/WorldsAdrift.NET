using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.Items;

namespace WorldsAdrift.Application.World.Inventories;

public interface IInventoryRepository
{
    Inventory? Find(CharacterUid character);

    void Save(CharacterUid character, Inventory inventory);

    void Delete(CharacterUid character);
}
