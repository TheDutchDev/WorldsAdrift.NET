using Bossa.Travellers.Motion;
using Bossa.Travellers.Ship;
using Improbable.Collections;
using Improbable.Corelibrary.Transforms;
using Improbable.Math;
using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Shipbuilding;
using WorldsAdrift.Domain.Ships;
using WorldsAdrift.Domain.World.Ships;

namespace WorldsAdrift.GameSchema.Ships;

internal sealed class ShipProtocol : IShipProtocol
{
    /// <summary>Clients let a frame dissolve as soon as this is not negative. Then nobody can stand on its beams either.</summary>
    private const int NotDissolving = -1;

    public static ShipPartCountData CountsOf(ShipEntity ship)
    {
        return new ShipPartCountData(Count(ShipPartKind.Sail), Count(ShipPartKind.Helm), Count(ShipPartKind.Core), Count(ShipPartKind.Reviver));

        uint Count(ShipPartKind kind) => (uint)ship.Parts.Count(part => part.Type.Kind == kind);
    }

    public IReadOnlyList<ComponentPayload> Describe(ShipEntity ship) =>
    [
        Payload.Of(new ShipPartCountState.Update().SetShipPartCountData(CountsOf(ship)).SetMass(ship.Mass)),
        Payload.Of(new ParentingMassAdderState.Update().SetMass(ship.Mass)),
        Payload.Of(new ShipLiftState.Update().SetTotalLift(ship.Lift)),
        Payload.Of(new DockableState.Update()
            .SetDocked(ship.Dock is not null)
            .SetDockEntityId(ship.Dock?.Id.ToGame() ?? NoEntity.Id)
            .SetDockLocation(ship.Position.ToCoordinates())
            .SetApproachingDock(false)),
        Payload.Of(FlightProtocol.TankOf(ship).ToUpdate()),
        Payload.Of(ReviverProtocol.OwnersOf(ship).ToUpdate()),
    ];

    public IReadOnlyList<ComponentPayload> Describe(ShipPartEntity part)
    {
        ShipPartStateData state = StateOf(part).Value;
        return
        [
            Payload.Of(Transforms.ChangeOf(part, isAtRest: part.Attachment is not null)),
            Payload.Of(new ShipRootState.Update().SetShipRoot(RootOf(part))),
            Payload.Of(new ShipPartState.Update()
                .SetAttached(state.attached)
                .SetAttachedTo(state.attachedTo)
                .SetHeld(state.held)
                .SetHeldBy(state.heldBy)
                .SetAttachPos(state.attachPos)
                .SetAttachRot(state.attachRot)
                .SetLastAttachment(state.lastAttachment)),
            .. part.Type.Kind == ShipPartKind.Deck ? [Payload.Of(new ShipDeckState.Update().SetVertices(CornersOf(part)))] : Array.Empty<ComponentPayload>(),
        ];
    }

    public ComponentPayload DescribeDissolving(ShipEntity ship) => Payload.Of(DissolvingOf(ship).ToUpdate());

    public static ReclaimableState.Data DissolvingOf(ShipEntity ship) =>
        new(timeTillReclaim: ship.IsDissolving ? (int)ShipEntity.TimeToDissolve.TotalSeconds : NotDissolving);

    public ComponentPayload DescribeLoad(IEnumerable<ShipPartEntity> parts) => Payload.Of(new TransformHierarchyState.Update()
        .SetChildren([.. parts.Select(part => new Child(part.Id.ToGame(), key: string.Empty))]));

    public static Option<Improbable.EntityId> RootOf(ShipPartEntity part) =>
        part.Attachment is { } attachment ? attachment.Ship.Id.ToGame() : new Option<Improbable.EntityId>();

    public static Improbable.Collections.List<Vector3f> CornersOf(ShipPartEntity deck) => [.. deck.Part.Corners.Select(corner => corner.ToGame())];

    public static ShipPanelState.Data PanelOf(ShipPartType panel)
    {
        PanelGrid grid = panel.Panel ?? throw new ArgumentException($"{panel.Id} is not a panel.", nameof(panel));
        return new ShipPanelState.Data(
            collidersW: grid.Columns,
            collidersH: grid.Rows,
            colliders: [.. grid.TilesOf(panel.Shape.Single()).Select(tile => new PanelCollider(tile.Position.ToGame(), tile.Rotation.ToGame(), tile.Size.ToGame()))],
            requestId: 0,
            enableBending: true);
    }

    public static ShipPartState.Data StateOf(ShipPartEntity part)
    {
        Improbable.EntityId parent = part.Attachment?.Parent.Id.ToGame() ?? NoEntity.Id;
        Vector3f position = (part.Attachment?.OnParent.Position ?? default).ToGame();
        Improbable.Corelib.Math.Quaternion rotation = (part.Attachment?.OnParent.Rotation ?? System.Numerics.Quaternion.Identity).ToGame();
        return new ShipPartState.Data(
            attached: part.Attachment is not null,
            attachedTo: parent,
            held: part.Carrier is not null,
            heldBy: part.Carrier?.Id.ToGame() ?? NoEntity.Id,
            heldByTool: NoEntity.Id,
            attachPos: position,
            attachRot: rotation,
            lastAttachment: new RelativeLocation(parent, position, rotation),
            prefabName: part.Prefab.Name,
            attachmentType: AttachmentTypeOf(part.Type.Kind),
            title: part.Type.Name,
            itemType: part.Type.Kind.ToString(),
            scale: new Vector3f(1, 1, 1),
            rarity: RarityOf(part.Part),
            playersPlacingPart: []);
    }

    /// <summary>The client's names for the places where a part can be put.</summary>
    private static string AttachmentTypeOf(ShipPartKind kind) => kind switch
    {
        ShipPartKind.Engine => "engine",
        ShipPartKind.Wing => "wing",
        ShipPartKind.Deck => "deckGrid",
        ShipPartKind.Helm => "deckForward",
        ShipPartKind.CoreUpgrade => "coreModule",
        ShipPartKind.Panel => "side",
        ShipPartKind.Decoration or ShipPartKind.Instrument or ShipPartKind.Lamp => "shipSurfaces",
        _ => "deck",
    };

    private static Option<Bossa.Travellers.Materials.SchematicsRarity> RarityOf(ShipPart part) =>
        part.Design is { } design
            ? (Bossa.Travellers.Materials.SchematicsRarity)(int)design.Rarity
            : new Option<Bossa.Travellers.Materials.SchematicsRarity>();
}
