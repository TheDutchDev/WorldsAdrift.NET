using Bossa.Travellers.Weather;
using Improbable.Math;
using WorldsAdrift.Domain.World.Weather;

namespace WorldsAdrift.GameSchema.Templates;

/// <summary>The wind in every region and the walls between them.</summary>
internal sealed class WeatherTemplates : IComponentTemplates
{
    public void AddTo(ComponentTemplateCatalog catalog)
    {
        catalog.Add((WeatherCellEntity cell) => WeatherProtocol.StateOf(cell.Breeze));
        catalog.Add((WallEntity wall) => new WallSegmentState.Data(
            NumberOf(wall.Wall.Kind), wall.Number, DirectionOf(wall.Wall), length: wall.Wall.Length / 2));
    }

    /// <summary>The numbers that the client uses. Those in between belong to walls that the original never had.</summary>
    private static int NumberOf(WallKind kind) => kind switch
    {
        WallKind.StormRift => 1,
        WallKind.SandStorm => 3,
        WallKind.WorldEnd => 5,
        _ => 0,
    };

    private static Vector3d DirectionOf(WeatherWall wall) => new(wall.Direction.X, 0, wall.Direction.Z);
}
