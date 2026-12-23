using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Unit.World;

public sealed class GearTests
{
    private static readonly ClientId Client = new(7);
    private static readonly Character Ayla = new(CharacterUid.New(), "Ayla");
    private static readonly ItemType Glider = new("glider", "Glider", "Equipment", "glider", Width: 3, Height: 4)
    {
        Slot = WearableSlot.Utility,
        Properties = new Dictionary<string, string> { ["health"] = "3", ["totalHealth"] = "3" },
    };

    private readonly WorldFixture _world = new(new WorldOptions());

    public GearTests()
    {
        _world.Inventories.Saved[Ayla.Uid] = [new Item(100, new ItemStack(Glider), Position: null)];
        _world.Enter(Client, Ayla);
    }

    private PlayerEntity Player => _world.SessionOf(Client).Player;

    [Fact]
    public void Gear_only_wears_while_it_is_used()
    {
        LetSecondsPass(5);
        Use(isActive: true);
        LetSecondsPass(2);
        Use(isActive: false);
        LetSecondsPass(5);

        Assert.Equal(1, Durability.Left(Assert.Single(_world.Inventories.Saved[Ayla.Uid]).Stack));
    }

    [Fact]
    public void Gear_breaks_after_its_time()
    {
        Use(isActive: true);
        LetSecondsPass(2);
        _world.Drain();
        LetSecondsPass(1);

        Assert.True(Player.Inventory.IsEmpty);
        Assert.Contains("update 2: 1081", _world.Drain());
    }

    [Fact]
    public void Gear_that_is_taken_off_is_turned_off()
    {
        Use(isActive: true);
        Player.Inventory.TakeOff(WearableSlot.Utility);
        Player.Inventory.Wear(100);
        LetSecondsPass(5);

        Assert.Equal(3, Durability.Left(Assert.Single(Player.Inventory.Items).Stack));
    }

    private void Use(bool isActive)
    {
        _world.GearProtocol.Use[WearableSlot.Utility] = isActive;
        _world.Update(Client, Player.Id, PlayerComponents.Gear);
    }

    private void LetSecondsPass(int count)
    {
        for (int second = 0; second < count; second++)
        {
            _world.Events.Publish(new SecondPassed(TimeSpan.FromSeconds(1)));
        }
    }
}
