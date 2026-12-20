using Bossa.Travellers.Analytics;
using Bossa.Travellers.Clock;
using Bossa.Travellers.Devconsole;
using Bossa.Travellers.Misc;
using Bossa.Travellers.Weather;
using Bossa.Travellers.World;
using Improbable.Math;
using Improbable.Worker;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Weather;

namespace WorldsAdrift.GameSchema.Templates;

/// <summary>World time, weather and the server health values shown in the client's debug screens.</summary>
internal sealed class EnvironmentTemplates : IComponentTemplates
{
    private const string ServerName = "local";

    public void AddTo(ComponentTemplateCatalog catalog)
    {
        AddToPlayersAndIslands(catalog, _ => new WorldData.Data(NoEntity.Id, time: 0.15f, timeRate: 1, days: 1));
        AddToPlayersAndIslands(catalog, _ => new FSimTimeState.Data(fsimTime: 0.15f, ServerName, epochTime: 0));
        catalog.Add((WeatherCellEntity cell) => WeatherProtocol.StateOf(cell.Breeze));
        AddToPlayersAndIslands(catalog, _ => new RadialStormState.Data(weight: 0));
        AddToPlayersAndIslands(catalog, _ => new GamePropertiesState.Data(properties: []));
        AddToPlayersAndIslands(catalog, _ => new GsimEventAuditState.Data(auditEventCounts: []));
        AddToPlayersAndIslands(catalog, entity => new DevelopmentConsoleState.Data(
            gsimHealthCheckTick: 0,
            gsimHealthCheckTickFrequency: 100,
            ServerName,
            entity.Position.ToCoordinates(),
            zone: string.Empty));
        AddToPlayersAndIslands(catalog, _ => new FsimStatus.Data(
            framesPerSecond: 60,
            fsimHealthCheckTick: 0,
            fsimHealthCheckTickFrequency: 100,
            ServerName,
            pveStatusBitmask: 0));
    }
    private static void AddToPlayersAndIslands<TComponent>(
        ComponentTemplateCatalog catalog, Func<WorldEntity, IComponentData<TComponent>> create)
        where TComponent : IComponentMetaclass
    {
        catalog.Add((PlayerEntity player) => create(player));
        catalog.Add((IslandEntity island) => create(island));
    }
}
