using System.Numerics;

namespace WorldsAdrift.Domain.World.Weather;

/// <summary>The air around a ship.</summary>
/// <param name="Wind">What fills the sails, in metres per second.</param>
/// <param name="Stream">What carries the whole ship along, in metres per second. An ordinary wind does not do that.</param>
/// <param name="Squall">The wall in which it is, or null.</param>
public sealed record Air(Vector3 Wind, Vector3 Stream, Squall? Squall)
{
    public static Air Calm { get; } = Breezy(Vector3.Zero);

    public static Air Breezy(Vector3 wind) => new(wind, Vector3.Zero, Squall: null);
}
