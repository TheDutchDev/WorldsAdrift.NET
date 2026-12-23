using System.Numerics;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.Ships;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Ships;
using WorldsAdrift.Persistence;
using WorldsAdrift.Persistence.Catalogue;

namespace WorldsAdrift.Unit.Persistence;

public sealed class JsonShipRepositoryTests : IDisposable
{
    private static readonly ItemCatalog Items = new();
    private static readonly ShipPartCatalog Parts = new();
    private static readonly ItemReader Reader = new(Items, new SchematicCatalog(Items, Parts), Parts);

    private readonly string _file = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.json");

    [Fact]
    public void Ships_survive_a_restart()
    {
        ItemStack iron = new(Items.Find("iron")!, 12) { };
        ShipPart deck = new(Parts.Parts.First(part => part.Kind == ShipPartKind.Deck), Design: null, [iron]) { Corners = [Vector3.Zero, Vector3.UnitX, Vector3.UnitZ] };
        ShipPart chest = new(Parts.Parts.First(part => part.Kind == ShipPartKind.Storage), Design: null, [iron])
        {
            Contents = [new Item(3, iron, new GridPosition(1, 2))],
        };
        LocalPlace place = new(new Vector3(1, 2, 3), Quaternion.CreateFromYawPitchRoll(1, 0, 0));
        ShipFrame frame = new("Ark", new HullCatalog().StandardDesigns[0].Hull, [iron]);
        StoredShip ship = new(frame, new WorldPosition(4, 5, 6), Quaternion.Identity,
            [new StoredAttachment(deck, Parent: null, place, place), new StoredAttachment(chest, Parent: 0, place, place)]);

        new JsonShipRepository(_file, Reader, Parts).Save(new StoredShips([ship], [new StoredPart(chest, ship.Position, ship.Rotation)]));
        StoredShips loaded = new JsonShipRepository(_file, Reader, Parts).Load();

        StoredShip restored = Assert.Single(loaded.Ships);
        Assert.Equal((ship.Frame.Name, ship.Position, ship.Rotation), (restored.Frame.Name, restored.Position, restored.Rotation));
        Assert.Equal(frame.Hull.Data, restored.Frame.Hull.Data);
        Assert.Equal(deck.Corners, restored.Parts[0].Part.Corners);
        Assert.Equal((0, place), (restored.Parts[1].Parent, restored.Parts[1].OnShip));
        Assert.Equal(12, Assert.Single(restored.Parts[1].Part.Contents).Stack.Amount);
        Assert.Equal(chest.Type, Assert.Single(loaded.LooseParts).Part.Type);
    }

    [Fact]
    public void There_are_no_ships_at_first() =>
        Assert.Empty(new JsonShipRepository(_file, Reader, Parts).Load().Ships);

    public void Dispose() => File.Delete(_file);
}
