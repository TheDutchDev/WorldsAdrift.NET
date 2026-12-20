using System.Numerics;
using WorldsAdrift.Domain.World.Ships;

namespace WorldsAdrift.Persistence;

internal sealed record LocalPlaceRecord(float X, float Y, float Z, RotationRecord Rotation)
{
    public static LocalPlaceRecord From(LocalPlace place) =>
        new(place.Position.X, place.Position.Y, place.Position.Z, RotationRecord.From(place.Rotation));

    public LocalPlace ToPlace() => new(new Vector3(X, Y, Z), Rotation.ToQuaternion());
}
