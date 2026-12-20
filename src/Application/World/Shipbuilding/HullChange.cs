using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Ships;

namespace WorldsAdrift.Application.World.Shipbuilding;

/// <summary>Returns whether the change was possible.</summary>
public delegate bool HullChange(PlayerEntity player, ShipyardEntity shipyard);
