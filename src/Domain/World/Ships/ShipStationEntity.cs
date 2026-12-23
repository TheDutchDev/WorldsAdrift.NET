using System.Numerics;
using WorldsAdrift.Domain.Crafting;
using WorldsAdrift.Domain.Ships;

namespace WorldsAdrift.Domain.World.Ships;

/// <summary>A place to craft on a ship: a stove or a loom.</summary>
public sealed class ShipStationEntity(EntityId id, ShipPart part, WorldPosition position, Quaternion rotation, CraftingPlace kind)
    : ShipPartEntity(id, part, position, rotation), IStation, IOccupiable
{
    private readonly WorkSpot _spot = new(kind);

    public PlayerEntity? User { get; set; }

    public Workbench? Workbench => _spot.Workbench;

    public PlayerEntity? Crafter => _spot.Crafter;

    protected override bool IsInUse => User is not null || _spot.HasMaterials;

    public bool IsFreeFor(PlayerEntity player) => User is null && _spot.IsFreeFor(player);

    public Workbench Open(PlayerEntity crafter) => _spot.Open(crafter);
}
