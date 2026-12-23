using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Weather;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Weather;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>Gives all regions around players the same wind, which changes slowly.</summary>
public sealed class ChangeWeather(WorldStage stage, WorldSessions sessions, Sky sky, IWeatherProtocol protocol)
    : IWeather, IEventHandler<SecondPassed>, IEventHandler<PhysicsDue>
{
    /// <summary>How many regions there are to every side of a player's.</summary>
    private const int Reach = 3;

    private static readonly TimeSpan Interval = TimeSpan.FromSeconds(10);

    private readonly Breeze _breeze = new();
    private readonly Dictionary<(int X, int Z), WeatherCellEntity> _cells = [];
    private TimeSpan _unannounced;

    public Air AirAt(WorldPosition position) => sky.AirAt(position, _breeze.Wind);

    /// <summary>The sky has far too many regions to describe them all.</summary>
    public void Handle(SecondPassed @event)
    {
        HashSet<(int X, int Z)> near = [.. sessions.All.SelectMany(session => RegionsAround(session.Player.Position))];
        foreach ((int X, int Z) region in _cells.Keys.Except(near).ToList())
        {
            _cells.Remove(region, out WeatherCellEntity? cell);
            stage.Remove(cell!);
        }

        foreach ((int X, int Z) region in near.Except(_cells.Keys).ToList())
        {
            WorldPosition corner = new(region.X * WeatherCellEntity.Size, 0, region.Z * WeatherCellEntity.Size);
            _cells.Add(region, stage.Add(id => new WeatherCellEntity(id, corner, _breeze)));
        }
    }

    /// <summary>What the server uses only changes together with what the clients know.</summary>
    public void Handle(PhysicsDue @event)
    {
        _unannounced += @event.Elapsed;
        if (_unannounced < Interval)
        {
            return;
        }

        _breeze.Advance(_unannounced);
        _unannounced = TimeSpan.Zero;
        foreach (WeatherCellEntity cell in _cells.Values)
        {
            stage.Update(cell, protocol.Describe(_breeze));
        }
    }

    private static IEnumerable<(int X, int Z)> RegionsAround(WorldPosition position)
    {
        int middleX = (int)Math.Floor(position.X / WeatherCellEntity.Size);
        int middleZ = (int)Math.Floor(position.Z / WeatherCellEntity.Size);
        return from x in Enumerable.Range(middleX - Reach, (2 * Reach) + 1)
               from z in Enumerable.Range(middleZ - Reach, (2 * Reach) + 1)
               select (x, z);
    }
}
