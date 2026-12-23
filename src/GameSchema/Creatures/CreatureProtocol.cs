using Bossa.Travellers.Creatures;
using Bossa.Travellers.Creatures.Conducts;
using Improbable.Collections;
using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Creatures;
using WorldsAdrift.Domain.World.Creatures;

namespace WorldsAdrift.GameSchema.Creatures;

internal sealed class CreatureProtocol(TimeProvider time) : ICreatureProtocol
{
    private const string KilledByPlayer = "Shot";

    /// <summary>The client knows animations by a checksum of their name. This is "beetle_death_pose"; manta rays just go limp.</summary>
    private static readonly AnimationCrossFadeRecord BeetleDeath = new(stateNameHash: -441548226, transitionDuration: 1);

    public static ConductPickerState.Data ConductOf(CreatureEntity creature) => new(
        creature.Temper.IsAngry ? ConductType.Attacking : ConductType.Wandering,
        activeConductTimestamp: 0,
        lockedMap: [],
        debugOverrideConduct: ConductType.None);

    public static AnimationControllerFSIMState.Data AnimationOf(CreatureEntity creature) => new(
        animationKilled: !creature.IsAlive && creature.Species.Habitat == Habitat.Sky,
        entityOfInterest: creature.Temper.Offender?.Id.ToGame() ?? NoEntity.Id,
        crossFadeRecord: !creature.IsAlive && creature.Species.Habitat == Habitat.Trees
            ? BeetleDeath
            : new Option<AnimationCrossFadeRecord>(),
        flying: creature.IsAlive,
        ramming: creature.Temper.IsAngry,
        feeding: false,
        shipLatch: false,
        feedingOnEntity: NoEntity.Id);

    public static HealthState.Data HealthOf(CreatureEntity creature) => new(creature.Health, creature.Species.Health);

    public IReadOnlyList<ComponentPayload> DescribeMood(CreatureEntity creature) =>
    [
        Payload.Of(new ConductPickerState.Update().SetActiveConduct(ConductOf(creature).Value.activeConduct)),
        Payload.Of(new AnimationControllerFSIMState.Update()
            .SetRamming(creature.Temper.IsAngry)
            .SetEntityOfInterest(AnimationOf(creature).Value.entityOfInterest)),
    ];

    public ComponentPayload DescribeHealth(CreatureEntity creature) =>
        Payload.Of(new HealthState.Update().SetCurrentHealth(creature.Health));

    public IReadOnlyList<ComponentPayload> DescribeDeath(CreatureEntity creature) =>
    [
        Payload.Of(new MortalityState.Update()
            .SetIsDead(true)
            .SetTimeOfDeath(time.GetUtcNow().ToUnixTimeMilliseconds())
            .SetCauseOfDeath(KilledByPlayer)),
        Payload.Of(AnimationOf(creature).ToUpdate()),
        Payload.Of(ConductOf(creature).ToUpdate()),
    ];
}
