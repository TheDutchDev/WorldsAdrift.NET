using Bossa.Travellers.Items;
using WorldsAdrift.Domain.World.Mounted;
using WorldsAdrift.Domain.World.Resources;
using WorldsAdrift.GameSchema.Ships;

namespace WorldsAdrift.GameSchema.Templates;

/// <summary>What players stick to other things.</summary>
internal sealed class MountTemplates : IComponentTemplates
{
    public void AddTo(ComponentTemplateCatalog catalog)
    {
        catalog.Add((BombEntity bomb) => GunProtocol.ExplosiveOf(bomb));
        catalog.Add((BombEntity bomb) => new BombState.Data(
            (int)BombEntity.Fuse.TotalMilliseconds, hasCountdownStarted: true, bomb.Blast.Cause?.Id.ToGame() ?? NoEntity.Id));
        catalog.Add((LifterEntity _) => new LifterState.Data(LifterEntity.Lift));
        catalog.Add((LifterEntity lifter) => ConditionStates.Salvageable(lifter.Yield));
        catalog.Add((LifterEntity _) => ConditionStates.Lasting);
        catalog.Add((MountedEntity mounted) => mounted is IPickUp ? Interactions.Of(mounted) : Interactions.None);
    }
}
