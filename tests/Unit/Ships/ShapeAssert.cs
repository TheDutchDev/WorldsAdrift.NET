using System.Numerics;

namespace WorldsAdrift.Unit.Ships;

internal static class ShapeAssert
{
    public static void Near(Vector3 expected, Vector3 actual, float tolerance = 0.001f) =>
        Assert.True(Vector3.Distance(expected, actual) < tolerance, $"Expected {expected} but it is {actual}.");
}
