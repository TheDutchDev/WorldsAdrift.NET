using System.Numerics;
using WorldsAdrift.Domain.Ships;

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
            ShipPartKind.Sail => new SailEntity(id, part, position, rotation),
            ShipPartKind.Generator => new GeneratorEntity(id, part, position, rotation),
            ShipPartKind.Storage => new ShipStorageEntity(id, part, position, rotation),
            _ => new ShipPartEntity(id, part, position, rotation),
        };
}
