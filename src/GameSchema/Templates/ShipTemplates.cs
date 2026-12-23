using Bossa.Travellers.Blight;
using Bossa.Travellers.Items;
using Bossa.Travellers.Misc;
using Bossa.Travellers.Motion.Prediction;
using Bossa.Travellers.Salvaging;
using Bossa.Travellers.Ship;
using Bossa.Travellers.Weather;
using Improbable.Collections;
using Improbable.Math;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Physics;
using WorldsAdrift.Domain.World.Ships;
using WorldsAdrift.GameSchema.Crafting;
using WorldsAdrift.GameSchema.Ships;

namespace WorldsAdrift.GameSchema.Templates;

/// <summary>Ship frames, and what they have in common with ship parts.</summary>
internal sealed class ShipTemplates(TimeProvider time) : IComponentTemplates
{
    public void AddTo(ComponentTemplateCatalog catalog)
    {
        AddFlight(catalog);
        AddCondition(catalog);
        AddShared(catalog, (ShipEntity ship) => (ship.Frame.Mass, ship.Condition, ship.Frame.Materials));
        AddShared(catalog, (ShipPartEntity part) => (part.Part.Mass, part.Condition, part.Part.Materials));
        catalog.Add((ShipEntity ship) => new CustomShipHullState.Data(ship.Frame.Hull.Data));
        catalog.Add((ShipEntity ship) => new ShipPartCountState.Data(ShipProtocol.CountsOf(ship), ship.Mass));
        catalog.Add((ShipEntity ship) => new UidState.Data(uid: ship.Id.Value));
        catalog.Add((ShipEntity ship) => ReviverProtocol.OwnersOf(ship));
        catalog.Add((ShipEntity _) => new ShipOwnersDeprecatedState.Data(ownersDeprecated: []));
    }

    private void AddFlight(ComponentTemplateCatalog catalog)
    {
        catalog.Add((ShipEntity ship) => new SSPPredictedMotionState.Data(
            extrapolate: true, ControlPoints.For(BodyMotion.Still(ship.Position, ship.Rotation), time.GetUtcNow())));
        catalog.Add((ShipEntity ship) => FlightProtocol.LeversOf(ship.Steering));
        catalog.Add((ShipEntity ship) => FlightProtocol.ControlsOf(ship));
        catalog.Add((ShipEntity ship) => new DockableState.Data(
            ship.Dock?.Id.ToGame() ?? NoEntity.Id, ship.Position.ToCoordinates(), ship.Dock is not null, approachingDock: false));
        catalog.Add((ShipEntity ship) => new ShipLiftState.Data(ship.Lift, totalTorque: new Vector3f(0, 0, 0), reliable: true));
        catalog.Add((ShipEntity ship) => FlightProtocol.TankOf(ship));
        catalog.Add((ShipEntity ship) => new ShipAtlasPulseState.Data(ShipDeviceProtocol.SecondsOfPulse(ship), activationCooldown: 0));
    }

    private static void AddCondition(ComponentTemplateCatalog catalog)
    {
        catalog.Add((ShipEntity _) => new LightningGeneratorState.Data(rateOfSpawn: 0));
        catalog.Add((ShipEntity ship) => ShipProtocol.DissolvingOf(ship));
    }

    private static void AddShared<TEntity>(
        ComponentTemplateCatalog catalog, Func<TEntity, (float Mass, Condition Condition, IReadOnlyList<ItemStack> Materials)> describe)
        where TEntity : WorldEntity
    {
        catalog.Add((TEntity _) => new CraftableSpawningState.Data(spawning: false, timeLeft: 0, totalTime: 0));
        catalog.Add((TEntity entity) => new ItemHealthState.Data(
            describe(entity).Condition.Left, describe(entity).Condition.Most, VulnerabilityState.Vulnerable, disableRepair: false));
        catalog.Add((TEntity entity) => new ItemHealthNormalizedState.Data(describe(entity).Condition.Share));
        catalog.Add((TEntity entity) => ConditionStates.Salvageable(
            entity.Prefab.Name, SlottedMaterials.Of(describe(entity).Materials), isSalvageable: entity is ShipPartEntity, isRepairable: true));
        catalog.Add((TEntity entity) => new OriginalMassState.Data(describe(entity).Mass));
        catalog.Add((TEntity entity) => new ParentingMassAdderState.Data(describe(entity).Mass, reliable: true));
        catalog.Add((TEntity _) => new LightningStrikableState.Data());
        catalog.Add((TEntity _) => new Bossa.Travellers.Physical.RigidbodyCollisionReporterState.Data(
            new Bossa.Travellers.Physical.RollAndDragData(string.Empty, string.Empty, 0, 0, new Vector3f(0, 0, 0), 0, isRoll: false)));
        catalog.Add((TEntity _) => ConditionStates.New);
        catalog.Add((TEntity _) => ConditionStates.Lasting);
    }
}
