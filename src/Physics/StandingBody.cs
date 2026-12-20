using BepuPhysics;
using BepuPhysics.Collidables;

namespace WorldsAdrift.Physics;

internal sealed record StandingBody(StaticHandle Handle, TypedIndex Shape);
