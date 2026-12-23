using System.Numerics;
using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.Ships;

namespace WorldsAdrift.Domain.World.Ships;

/// <summary>Brings one player back to life on the ship it stands on. The further away that player died, the more charge it takes.</summary>
public sealed class ReviverEntity(EntityId id, ShipPart part, WorldPosition position, Quaternion rotation)
    : ShipPartEntity(id, part, position, rotation)
{
    /// <summary>The part of a full charge that the longest distance takes.</summary>
    public const float MostNeeded = 0.25f;

    /// <summary>Within this distance in metres it takes nothing. A guess.</summary>
    private const float FreeDistance = 1_000;

    /// <summary>From this distance in metres it takes the most. A guess.</summary>
    private const float LongestDistance = 10_000;

    /// <summary>The client considers less than this as nothing.</summary>
    private const float Nothing = 0.001f;

    private static readonly Vector3 AbovePad = new(0, 1.3f, 0);

    public Registration? Owner { get; private set; } = part.Owner;

    /// <summary>From 0 to 1.</summary>
    public float Charge { get; private set; } = part.Charge;

    public override ShipPart Part => base.Part with { Owner = Owner, Charge = Charge };

    /// <summary>Where the player comes back, seen from the ship.</summary>
    public LocalPlace Arrival => PlaceOnShip with { Position = PlaceOnShip.Position + AbovePad };

    public static float CostOver(float distance) =>
        MostNeeded * Math.Clamp((distance - FreeDistance) / (LongestDistance - FreeDistance), 0, 1);

    public bool IsOf(CharacterUid character) => Owner?.Character == character;

    public void Register(PlayerEntity player) => Owner = new Registration(player.Character.Uid, player.Character.Name ?? string.Empty);

    public void Release() => Owner = null;

    /// <summary>Uses what is needed. It also works without any charge, but then it returns false: the ship has to pay for it.</summary>
    public bool Discharge(float distance)
    {
        float cost = CostOver(distance);
        bool isEnough = Charge >= Nothing || cost < Nothing;
        Charge = Math.Max(0, Charge - cost);
        return isEnough;
    }

    /// <summary>Returns whether that made a difference.</summary>
    public bool Recharge(float amount)
    {
        float before = Charge;
        Charge = Math.Min(1, Charge + amount);
        return Charge > before;
    }
}
