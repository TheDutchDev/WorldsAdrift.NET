using System.Numerics;
using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Weather;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Weather;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>Gives all regions around the island the same wind, which changes slowly.</summary>
public sealed class ChangeWeather(WorldStage stage, IWeatherProtocol protocol)
    : IWeather, IEventHandler<WorldStarted>, IEventHandler<PhysicsDue>
{
    /// <summary>How many regions there are to every side of the middle.</summary>
    private const int Reach = 3;

    private static readonly TimeSpan Interval = TimeSpan.FromSeconds(10);

    private readonly Breeze _breeze = new();
    private readonly List<WeatherCellEntity> _cells = [];
    private TimeSpan _unannounced;

    public Vector3 WindAt(WorldPosition position) => _breeze.Wind;

    public void Handle(WorldStarted @event)
    {
        foreach (int x in Enumerable.Range(-Reach, (2 * Reach) + 1))
        {
            foreach (int z in Enumerable.Range(-Reach, (2 * Reach) + 1))
            {
                WorldPosition corner = new(x * WeatherCellEntity.Size, 0, z * WeatherCellEntity.Size);
                _cells.Add(stage.Add(id => new WeatherCellEntity(id, corner, _breeze)));
            }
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
        foreach (WeatherCellEntity cell in _cells)
        {
            stage.Update(cell, protocol.Describe(_breeze));
        }
    }
}
