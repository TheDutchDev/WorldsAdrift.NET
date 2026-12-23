using System.Numerics;
using WorldsAdrift.Application.World.Surviving;
using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Ships;

namespace WorldsAdrift.Application.World.Travelling;

/// <summary>Remembers where players are. Someone aboard their own ship is found there again, wherever it is by then.</summary>
public sealed class Logbook(IWhereaboutsRepository repository, Revivers revivers)
{
    public void Write(PlayerEntity player) => repository.Save(player.Character.Uid, new Whereabouts(player.Position, player.HasLeftHaven)
    {
        OnOwnShip = revivers.ShipOf(player.Character.Uid) is { } ship && ship.Carries(player.Position)
            ? WorldPosition.Origin + Vector3.Transform(player.Position - ship.Position, Quaternion.Inverse(ship.Rotation))
            : null,
    });

    public Whereabouts? Read(CharacterUid character) =>
        repository.Find(character) is not { } last ? null
        : last.OnOwnShip is { } place && revivers.ShipOf(character) is { } ship
            ? last with { Position = ship.Position + Vector3.Transform(place - WorldPosition.Origin, ship.Rotation) }
            : last;

    public void Forget(CharacterUid character) => repository.Delete(character);
}
