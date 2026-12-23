using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Flying;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Ships;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>Engines get hot while they work, and cool down when they do not.</summary>
public sealed class HeatEngines(GameWorld world, WorldStage stage, IFlightProtocol protocol) : IEventHandler<SecondPassed>
{
    public void Handle(SecondPassed @event)
    {
        foreach (EngineEntity engine in world.Entities.OfType<EngineEntity>())
        {
            if (engine.Heat.Advance(MathF.Abs(engine.Spin), @event.Elapsed))
            {
                stage.Update(engine, protocol.DescribeHeat(engine));
            }
        }
    }
}
