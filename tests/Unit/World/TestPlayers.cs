using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Unit.World;

internal static class TestPlayers
{
    public static PlayerEntity At(WorldPosition position) =>
        new(new EntityId(2), new Character(CharacterUid.New()), position, new Inventory(), null!, null!);
}
