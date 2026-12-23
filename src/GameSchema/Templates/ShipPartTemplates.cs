using Bossa.Travellers.Controls;
using Bossa.Travellers.Materials;
using Bossa.Travellers.Physical;
using Bossa.Travellers.Player;
using Bossa.Travellers.Ship;
using Improbable.Collections;
using Improbable.Math;
using WorldsAdrift.Domain.Ships;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Ships;
using WorldsAdrift.Domain.World.Ships.Flight;
using WorldsAdrift.GameSchema.Items;
using WorldsAdrift.GameSchema.Ships;

namespace WorldsAdrift.GameSchema.Templates;

/// <summary>What is particular to each kind of ship part.</summary>
internal sealed class ShipPartTemplates : IComponentTemplates
{
    private static readonly ShipPartKind[] Breakable =
    [
        ShipPartKind.Core, ShipPartKind.CoreUpgrade, ShipPartKind.Storage, ShipPartKind.Lamp, ShipPartKind.Cannon, ShipPartKind.SwivelGun,
        ShipPartKind.Instrument,
    ];

    private static readonly ShipPartKind[] Modular = [ShipPartKind.Engine, ShipPartKind.Wing, ShipPartKind.Cannon, ShipPartKind.SwivelGun];

    private static readonly ShipPartKind[] Usable =
    [
        ShipPartKind.Helm, ShipPartKind.Core, ShipPartKind.Sail, ShipPartKind.Generator, ShipPartKind.Storage, ShipPartKind.Reviver,
        ShipPartKind.Lamp, ShipPartKind.Cannon, ShipPartKind.SwivelGun, ShipPartKind.Horn, ShipPartKind.Radio,
        ShipPartKind.Stove, ShipPartKind.Loom, ShipPartKind.Seat,
    ];

    public static bool IsBreakable(ShipPartEntity part) => Breakable.Contains(part.Type.Kind);

    public void AddTo(ComponentTemplateCatalog catalog)
    {
        catalog.Add((ShipPartEntity part) => ShipProtocol.StateOf(part));
        catalog.Add((ShipPartEntity part) => new ShipRootState.Data(ShipProtocol.RootOf(part), isRoot: false));
        catalog.Add((ShipPartEntity _) => new DetachFromParentWhenUnderHealthThresholdState.Data(healthThreshold: 0));
        // Several kinds of parts look a bit different each time. Without this number they are invisible, and break the lift tool.
        catalog.Add((ShipPartEntity part) => new ShipPartVariationsSeedState.Data((int)part.Id.Value));
        catalog.Add((ShipStorageEntity storage) => ContainerContents.Of(storage));
        catalog.Add((SailEntity sail) => new SailState.Data(sail.IsUnfurled, SailEntity.Power));
        catalog.Add((SailEntity _) => new PhysicsHingesState.Data(hinges: []));

        AddFor(catalog, Usable, part => Interactions.Of(part));
        AddFor(catalog, Breakable, part => new IsTooDamagedToWorkState.Data(part.Condition.LeastToWork, part.Condition.IsWorking));
        AddFor(catalog, Modular, part => new ModularShipPartState.Data(new Map<string, string>(ModulesOf(part))));
        catalog.Add((EngineEntity engine) => FlightProtocol.OverheatingOf(engine));
        catalog.Add((EngineEntity engine) => FlightProtocol.TemperatureOf(engine));
        AddFor(catalog, [ShipPartKind.Deck], part => new ShipDeckState.Data(ShipProtocol.CornersOf(part)));
        AddFor(catalog, [ShipPartKind.Panel], part => ShipProtocol.PanelOf(part.Type));
        AddFor(catalog, [ShipPartKind.Instrument], FlightProtocol.GaugeOf);
        catalog.Add((RadioEntity radio) => new AllianceRadioState.Data(ShipDeviceProtocol.UserOf(radio)));
        catalog.Add((LampEntity lamp) => new LampState.Data(lamp.IsLit));
        AddFor(catalog, [ShipPartKind.Horn], _ => new HornState.Data(charge: 0));
        catalog.Add((ReviverEntity reviver) => ReviverProtocol.StateOf(reviver));
        AddControls(catalog);
    }

    private static void AddControls(ComponentTemplateCatalog catalog)
    {
        catalog.Add((HelmEntity helm) => FlightProtocol.LeversOf(helm.Attachment?.Ship.Steering ?? Steering.Neutral));
        catalog.Add((EngineEntity engine) => FlightProtocol.StateOf(engine));
        catalog.Add((WingEntity wing) => FlightProtocol.StateOf(wing));
    }

    private static void AddFor<TComponent>(
        ComponentTemplateCatalog catalog, ShipPartKind[] kinds, Func<ShipPartEntity, Improbable.Worker.IComponentData<TComponent>> create)
        where TComponent : Improbable.Worker.IComponentMetaclass =>
        catalog.Add<TComponent, ShipPartEntity>(part => kinds.Contains(part.Type.Kind) ? create(part) : null);

    private static IReadOnlyDictionary<string, string> ModulesOf(ShipPartEntity part) =>
        part.Part.Design?.Modules ?? new Dictionary<string, string>();
}
