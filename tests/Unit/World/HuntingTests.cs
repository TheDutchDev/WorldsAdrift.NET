using System.Numerics;
using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Shooting;
using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Creatures;
using WorldsAdrift.Domain.World.Physics;
using WorldsAdrift.Unit.Items;

namespace WorldsAdrift.Unit.World;

public sealed class HuntingTests
{
    private const int PistolSlot = 4;

    private static readonly ClientId Client = new(7);
    private static readonly TimeSpan Tick = TimeSpan.FromSeconds(0.05);

    private readonly WorldFixture _world = new(new WorldOptions { IslandPrefab = "island", SpawnPoint = WorldPosition.Origin });
    private readonly PlayerEntity _player;

    public HuntingTests()
    {
        _world.SpeciesCatalog.Species.Add(TestSpecies.Manta);
        _world.Events.Publish(new WorldStarted());
        _world.Enter(Client, new Character(CharacterUid.New()));
        _world.Events.Publish(new PrefabLoaded(Client, new Prefab(TestSpecies.Manta.Prefab)));
        _world.Drain();
        _player = _world.Find<PlayerEntity>().Single();
        _player.Inventory.Add(new ItemStack(TestItems.Pistol, 1));
        _player.Inventory.Add(new ItemStack(TestItems.Bullets, 3));
        _player.Inventory.AssignToHotBar(_player.Inventory.Items.Single(item => item.Stack.Type == TestItems.Pistol).Id, PistolSlot);
    }

    private IReadOnlyList<CreatureEntity> Herd => [.. _world.Find<CreatureEntity>()];

    [Fact]
    public void A_herd_lives_far_from_the_player_and_moves_around()
    {
        CreatureEntity creature = Herd[0];
        WorldPosition before = creature.Position;

        Wait(Tick);

        Assert.Equal(2, Herd.Count);
        Assert.NotEqual(before, creature.Position);
        Assert.Contains($"update {creature.Id.Value}: 190602", _world.Drain());
    }

    [Fact]
    public void Who_comes_too_close_makes_the_whole_herd_angry()
    {
        _player.MoveTo(Herd[0].Position + new Vector3(0, -5, 0), Quaternion.Identity, TimeSpan.Zero);

        Wait(Tick);

        Assert.All(Herd, creature => Assert.Equal(_player, creature.Temper.Offender));
    }

    [Fact]
    public void Nobody_notices_a_player_behind_a_rock()
    {
        _world.Physics.IsEverythingBlocked = true;
        _player.MoveTo(Herd[0].Position + new Vector3(0, -5, 0), Quaternion.Identity, TimeSpan.Zero);

        Wait(Tick);

        Assert.All(Herd, creature => Assert.False(creature.Temper.IsAngry));
    }

    [Fact]
    public void Creatures_forget_after_a_while()
    {
        DrawPistol();
        Shoot(Herd[0]);
        Assert.True(Herd[0].Temper.IsAngry);

        _player.MoveTo(Herd[0].Position + new Vector3(0, -500, 0), Quaternion.Identity, TimeSpan.Zero);
        Wait(Tick);

        Assert.False(Herd[0].Temper.IsAngry);
    }

    [Fact]
    public void A_dead_creature_falls_leaves_meat_and_is_replaced()
    {
        DrawPistol();
        CreatureEntity creature = Herd[0];
        Assert.Null(creature.Yield);

        Shoot(creature);
        Shoot(creature);
        Assert.True(creature.IsAlive);
        Shoot(creature);

        Assert.False(creature.IsAlive);
        Assert.Contains(creature.Id, _world.Physics.Falling);
        _world.Events.Publish(new EntityShot(_world.SessionOf(Client), creature, creature.Position));
        Assert.Equal(1, _player.Inventory.Count("oak"));
        Assert.Single(Herd);

        _world.Events.Publish(new CreatureDue(creature.Herd));
        Assert.Equal(2, Herd.Count);
    }

    [Fact]
    public void Firing_uses_up_bullets_until_there_are_none()
    {
        DrawPistol();
        Assert.Equal(3, _player.Ammunition);

        foreach (int _ in Enumerable.Range(0, 4))
        {
            _world.Update(Client, _player.Id, PlayerComponents.Firing);
        }

        Assert.Equal(0, _player.Ammunition);
        Shoot(Herd[0]);
        Assert.Equal(TestSpecies.Manta.Health, Herd[0].Health);
    }

    [Fact]
    public void Without_a_pistol_in_hand_nothing_is_hit()
    {
        Shoot(Herd[0]);

        Assert.Equal(TestSpecies.Manta.Health, Herd[0].Health);
        Assert.Null(_player.Ammunition);
    }

    [Fact]
    public void A_pistol_does_not_reach_across_the_island()
    {
        DrawPistol();
        Shoot(Herd[0], distance: 60);

        Assert.Equal(TestSpecies.Manta.Health, Herd[0].Health);
    }

    private void DrawPistol()
    {
        _world.HotBarProtocol.SelectedSlot = PistolSlot;
        _world.Update(Client, _player.Id, PlayerComponents.Interaction);
    }

    private void Shoot(CreatureEntity creature, float distance = 20)
    {
        _player.MoveTo(creature.Position + new Vector3(0, -distance, 0), Quaternion.Identity, TimeSpan.Zero);
        _world.FirearmProtocol.Impact = new BulletImpact(creature.Id, new LocalPlace(Vector3.Zero, Quaternion.Identity), DamageMultiplier: 1);
        _world.Update(Client, _player.Id, PlayerComponents.BulletImpact);
    }

    private void Wait(TimeSpan duration) => _world.Events.Publish(new PhysicsDue(duration, DateTimeOffset.UnixEpoch));
}
