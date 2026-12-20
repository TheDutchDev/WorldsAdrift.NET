using System.Numerics;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Placing;

public sealed record PlaceRequest(int ItemId, WorldPosition Position, Quaternion Rotation);
