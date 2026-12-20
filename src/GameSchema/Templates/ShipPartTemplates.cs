using Bossa.Travellers.Controls;
using Bossa.Travellers.Materials;
using Bossa.Travellers.Physical;
using Bossa.Travellers.Player;
using Bossa.Travellers.Ship;
using Improbable.Collections;
using Improbable.Math;
using WorldsAdrift.Domain.Ships;
using WorldsAdrift.Domain.World.Ships;
using WorldsAdrift.Domain.World.Ships.Flight;
using WorldsAdrift.GameSchema.Items;
using WorldsAdrift.GameSchema.Ships;

namespace WorldsAdrift.GameSchema.Templates;

/// <summary>What is particular to each kind of ship part.</summary>
internal sealed class ShipPartTemplates : IComponentTemplates
{
    private const int HealthPerResilience = 20;
    private const float BrokenBelow = 0.2f;
    private const float OverheatTemperature = 100;
    private const float CoolTemperature = 50;

    private static readonly ShipPartKind[] Breakable =
    [
        ShipPartKind.Core, ShipPartKind.CoreUpgrade, ShipPartKind.Storage, ShipPartKind.Lamp, ShipPartKind.Cannon, ShipPartKind.SwivelGun,
    ];

    private static readonly ShipPartKind[] Modular = [ShipPartKind.Engine, ShipPartKind.Wing, ShipPartKind.Cannon, ShipPartKind.SwivelGun];

    private static readonly ShipPartKind[] Hot = [ShipPartKind.Engine, ShipPartKind.Cannon, ShipPartKind.SwivelGun];

    private static readonly ShipPartKind[] Usable =
    [
        ShipPartKind.Helm, ShipPartKind.Core, ShipPartKind.Sail, ShipPartKind.Generator, ShipPartKind.Storage, ShipPartKind.Reviver,
        ShipPartKind.Lamp, ShipPartKind.Cannon, ShipPartKind.SwivelGun, ShipPartKind.Horn, ShipPartKind.Stove, ShipPartKind.Loom,
    ];

    public static int HealthOf(ShipPartEntity part) =>
        Math.Max(1, part.Part.Design?.Stats.GetValueOrDefault("hpStat") ?? part.Type.Resilience) * HealthPerResilience;

    public void AddTo(ComponentTemplateCatalog catalog)
    {
        catalog.Add((ShipPartEntity part) => ShipProtocol.StateOf(part));
        catalog.Add((ShipPartEntity part) => new ShipRootState.Data(ShipProtocol.RootOf(part), isRoot: false));
        catalog.Add((ShipPartEntity _) => new DetachFromParentWhenUnderHealthThresholdState.Data(healthThreshold: 0));
        catalog.Add((ShipStorageEntity storage) => ContainerContents.Of(storage));
        catalog.Add((SailEntity sail) => new SailState.Data(sail.IsUnfurled, SailEntity.Power));
        catalog.Add((SailEntity _) => new PhysicsHingesState.Data(hinges: []));

        AddFor(catalog, Usable, part => Interactions.Of(part));
        AddFor(catalog, Breakable, _ => new IsTooDamagedToWorkState.Data(BrokenBelow, isFunctional: true));
        AddFor(catalog, Modular, part => new ModularShipPartState.Data(new Map<string, string>(ModulesOf(part))));
        AddFor(catalog, Hot, _ => new OverheatingShipPartState.Data(
            canSupercool: false, OverheatTemperature, CoolTemperature, isSupercooling: false, isOverheated: false));
        AddFor(catalog, Hot, _ => new TemperatureState.Data(temperature: 0, coolingFactor: 1));
        AddFor(catalog, [ShipPartKind.Deck], part => new ShipDeckState.Data(ShipProtocol.CornersOf(part)));
        AddFor(catalog, [ShipPartKind.Panel], _ => new ShipPanelState.Data(
            collidersW: 0, collidersH: 0, colliders: [], requestId: 0, enableBending: true));
        AddFor(catalog, [ShipPartKind.Panel, ShipPartKind.Storage], part => new ShipPartVariationsSeedState.Data((int)part.Id.Value));
        AddFor(catalog, [ShipPartKind.Instrument], FlightProtocol.GaugeOf);
        catalog.Add((LampEntity lamp) => new LampState.Data(lamp.IsLit));
        AddFor(catalog, [ShipPartKind.Horn], _ => new HornState.Data(charge: 0));
        AddFor(catalog, [ShipPartKind.Reviver], _ => new RespawnPointState.Data(
            NoEntity.Id,
            ownerPlayerCharacterUid: string.Empty,
            ownerPlayerNameOld: string.Empty,
            stopWorkingAfter: 0,
            charge: 100,
            ownerPlayerName: string.Empty,
            chargeCostCache: new Option<float>()));
        AddControls(catalog);
    }

    private static void AddControls(ComponentTemplateCatalog catalog)
    {
        catalog.Add((HelmEntity helm) => FlightProtocol.LeversOf(helm.Attachment?.Ship.Steering ?? Steering.Neutral));
        catalog.Add((EngineEntity engine) => FlightProtocol.StateOf(engine, OverheatTemperature));
        catalog.Add((WingEntity wing) => FlightProtocol.StateOf(wing));
        AddFor(catalog, [ShipPartKind.Cannon, ShipPartKind.SwivelGun], _ => new TurretState.Data(
            yaw: 0, pitch: 0, hasPilot: false, yawConstraint: new Option<float>()));
    }

    private static void AddFor<TComponent>(
        ComponentTemplateCatalog catalog, ShipPartKind[] kinds, Func<ShipPartEntity, Improbable.Worker.IComponentData<TComponent>> create)
        where TComponent : Improbable.Worker.IComponentMetaclass =>
        catalog.Add<TComponent, ShipPartEntity>(part => kinds.Contains(part.Type.Kind) ? create(part) : null);

    private static IReadOnlyDictionary<string, string> ModulesOf(ShipPartEntity part) =>
        part.Part.Design?.Modules ?? new Dictionary<string, string>();
}
