using System.Numerics;
using WorldsAdrift.Domain.Crafting;
using WorldsAdrift.Domain.Ships;
using WorldsAdrift.Domain.World.Ships.Guns;

namespace WorldsAdrift.Domain.World.Ships;

public static class ShipPartFactory
{
    public static ShipPartEntity ToEntity(this ShipPart part, EntityId id, WorldPosition position, Quaternion rotation) =>
        part.Type.Kind switch
        {
            ShipPartKind.Helm => new HelmEntity(id, part, position, rotation),
            ShipPartKind.Engine => new EngineEntity(id, part, position, rotation),
            ShipPartKind.Wing => new WingEntity(id, part, position, rotation),
            ShipPartKind.Lamp => new LampEntity(id, part, position, rotation),
            ShipPartKind.Horn => new HornEntity(id, part, position, rotation),
            ShipPartKind.Radio => new RadioEntity(id, part, position, rotation),
            ShipPartKind.Sail => new SailEntity(id, part, position, rotation),
            ShipPartKind.Generator => new GeneratorEntity(id, part, position, rotation),
            ShipPartKind.Cannon => new CannonEntity(id, part, position, rotation),
            ShipPartKind.SwivelGun => new SwivelGunEntity(id, part, position, rotation),
            ShipPartKind.Reviver => new ReviverEntity(id, part, position, rotation),
            ShipPartKind.Stove => new ShipStationEntity(id, part, position, rotation, CraftingPlace.Fire),
            ShipPartKind.Loom => new ShipStationEntity(id, part, position, rotation, CraftingPlace.Loom),
            ShipPartKind.Seat => new SeatEntity(id, part, position, rotation),
            ShipPartKind.Storage => new ShipStorageEntity(id, part, position, rotation),
            _ => new ShipPartEntity(id, part, position, rotation),
        };
}
