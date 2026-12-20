using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Unit.World;

internal static class TestPlayers
{
    public static PlayerEntity At(WorldPosition position) => new GameWorld(new Prefab("island"), position).CreatePlayer(
        new EntityId(2), new Character(CharacterUid.New()), new Inventory(), null!, null!);
}
