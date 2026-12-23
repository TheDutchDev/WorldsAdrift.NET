using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Islands;
using WorldsAdrift.Domain.World.Placed;
using WorldsAdrift.Domain.World.Turrets;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>Puts turrets on an island, but not where they would shoot at what players have built.</summary>
public sealed class PlaceTurrets(GameWorld world, WorldStage stage, ITurretCatalog turrets) : IEventHandler<IslandExplored>
{
    public void Handle(IslandExplored @event)
    {
        PlacedEntity[] placed = [.. world.Entities.OfType<PlacedEntity>()];
        foreach (PrefabSpot spot in @event.Layout.Turrets)
        {
            TurretType type = turrets.All.First(turret => turret.LooksLike(spot.Prefab));
            if (!placed.Any(item => (item.Position - spot.Position).Length() < type.LostRange))
            {
                stage.Add(id => new TurretEntity(id, type, @event.Island, spot));
            }
        }
    }
}
