using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.Ships;

namespace WorldsAdrift.Domain.World.Ships;

/// <summary>A ship that can be built again.</summary>
/// <param name="Name">What its owner calls it.</param>
/// <param name="Ship">How the ship was, without damage or paint and without anything in it.</param>
public sealed record ShipBlueprint(string Name, StoredShip Ship)
{
    public static ShipBlueprint Of(string name, ShipEntity ship)
    {
        StoredShip stored = ship.ToStoredShip();
        return new ShipBlueprint(name, stored with
        {
            Frame = stored.Frame with { Damage = 0, Materials = [.. stored.Frame.Materials.Select(Dye.Strip)] },
            Parts = [.. stored.Parts.Select(part => part with { Part = Blank(part.Part) })],
            Neglect = TimeSpan.Zero,
        });
    }

    private static ShipPart Blank(ShipPart part) =>
        new(part.Type, part.Design, [.. part.Materials.Select(Dye.Strip)]) { Corners = part.Corners };
}
