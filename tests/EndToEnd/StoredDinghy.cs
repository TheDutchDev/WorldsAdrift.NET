using System.Numerics;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.Ships;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Placed;
using WorldsAdrift.Domain.World.Ships;
using WorldsAdrift.Persistence;
using WorldsAdrift.Persistence.Catalogue;

namespace WorldsAdrift.EndToEnd;

/// <summary>A small ship with one deck in a shipyard, as an earlier run of the server would have stored it.</summary>
internal static class StoredDinghy
{
    private static readonly ItemCatalog Items = new();
    private static readonly ShipPartCatalog Parts = new();
    private static readonly Prefab Island = new("949069116@Island");
    private static readonly WorldPosition YardPosition = new(0, 10, 0);

    /// <param name="directory">Where the server keeps its files.</param>
    /// <param name="attached">What stands on the deck.</param>
    /// <param name="loose">What lies near the shipyard.</param>
    public static void Write(string directory, IReadOnlyList<ShipPartKind>? attached = null, IReadOnlyList<ShipPartKind>? loose = null)
    {
        ItemStack iron = new(Items.Find("iron")!, 8);
        PlacedItem yard = new(new ItemStack(Items.Find("shipyard")!), YardPosition, Quaternion.Identity, Contents: []);
        ShipFrame frame = new("Ark", new HullCatalog().StandardDesigns[0].Hull, [iron]);
        WorldPosition berth = new ShipyardEntity(new EntityId(1), yard).BerthOf(frame.Hull);
        ShipPart deck = PartOf(ShipPartKind.Deck) with { Corners = [new Vector3(-1, 0, -1), new Vector3(0, 0, 1), new Vector3(1, 0, -1)] };
        LocalPlace onDeck = new(Vector3.Zero, Quaternion.Identity);
        LocalPlace onShip = new(Vector3.UnitY, Quaternion.Identity);
        StoredShip ship = new(
            frame,
            berth,
            Quaternion.Identity,
            [
                new StoredAttachment(deck, Parent: null, onShip, onShip),
                .. (attached ?? []).Select(kind => new StoredAttachment(PartOf(kind), Parent: 0, onDeck, onShip)),
            ]);
        StoredPart[] lying =
            [.. (loose ?? []).Select(kind => new StoredPart(PartOf(kind), new WorldPosition(3, 12, 3), Quaternion.Identity))];

        new JsonPlacedItemRepository(Path.Combine(directory, RunningServer.PlacedItemFile), Items).Save(Island, [yard]);
        new JsonShipRepository(Path.Combine(directory, RunningServer.ShipFile), Items, Parts).Save(Island, new StoredShips([ship], lying));

        ShipPart PartOf(ShipPartKind kind) => new(Parts.Parts.First(part => part.Kind == kind), Design: null, [iron]);
    }
}
