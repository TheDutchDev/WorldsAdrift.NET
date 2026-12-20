namespace WorldsAdrift.Domain.Ships;

/// <summary>A place in the grid on which a hull is drawn.</summary>
/// <param name="Number">Counts from the back of the ship to the front.</param>
/// <param name="Deck">Counts upwards.</param>
public readonly record struct HullPlace(int Number, int Deck)
{
    public HullPlace Forward => this with { Number = Number + 1 };

    public HullPlace Above => this with { Deck = Deck + 1 };
}
