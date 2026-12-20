using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Creatures;

namespace WorldsAdrift.Application.World.Creatures;

/// <summary>Makes creatures angry and calms them down, and lets players see that.</summary>
public sealed class CreatureMoods(GameWorld world, WorldStage stage, ICreatureProtocol protocol)
{
    /// <summary>In metres. A guess.</summary>
    private const float LongestPursuit = 60;

    /// <summary>The whole herd comes to its aid.</summary>
    public void Provoke(CreatureEntity creature, PlayerEntity offender)
    {
        foreach (CreatureEntity member in creature.Herd.Members)
        {
            Change(member, temper => temper.Provoke(offender));
        }
    }

    public void Cool(CreatureEntity creature, TimeSpan elapsed)
    {
        if (creature.Temper.Offender is { } offender)
        {
            bool isGone = !offender.Health.IsAlive
                || !world.Contains(offender)
                || (offender.Position - creature.Position).Length() > LongestPursuit;
            Change(creature, temper =>
            {
                temper.Cool(elapsed);
                if (isGone)
                {
                    temper.Forgive();
                }
            });
        }
    }

    private void Change(CreatureEntity creature, Action<Temper> change)
    {
        bool wasAngry = creature.Temper.IsAngry;
        change(creature.Temper);
        if (creature.Temper.IsAngry != wasAngry)
        {
            stage.Update(creature, protocol.DescribeMood(creature));
        }
    }
}
