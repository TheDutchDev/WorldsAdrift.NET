using System.Globalization;
using System.Text.Json;
using Bossa.Travellers.Controls;
using Bossa.Travellers.Interact;
using Bossa.Travellers.Motion.Prediction;
using Bossa.Travellers.Ship;
using Improbable;
using Improbable.Corelibrary.Transforms;
using Improbable.Math;
using WorldsAdrift.Domain.Ships;

namespace WorldsAdrift.EndToEnd;

public sealed class FlyingTests : IAsyncLifetime
{
    private readonly RunningServer _server = new(directory =>
        StoredDinghy.Write(directory, attached: [ShipPartKind.Core, ShipPartKind.Helm, ShipPartKind.Sail]));
    private WorldClient _client = null!;
    private Islander _islander = null!;

    public async Task InitializeAsync()
    {
        _client = _server.EnterWorld(await _server.VisitLobby("Ayla"));
        _islander = new Islander(_client);
        _client.WaitForAuthority<ShipControlInput>(_islander.Entity);
    }

    public Task DisposeAsync()
    {
        _client.Dispose();
        _server.Dispose();
        return Task.CompletedTask;
    }

    [Fact]
    public void A_pilot_takes_off_and_the_ship_returns_by_itself()
    {
        EntityId ship = _client.WaitForEntity("ShipFrame");
        EntityId helm = _client.WaitForEntity("Helm01");
        List<ShipControlPoint> path = [];
        _client.OnUpdate<SSPPredictedMotionState>(update =>
            path.Add(((SSPPredictedMotionState.Update)update).latestControlPoint.Value.Value));

        _islander.Open(helm);
        _client.WaitUntil(() => Pilot.drivingEntityId == ship && Pilot.controlEntityId == helm, "the player to steer");
        _client.WaitUntil(() => CarriedBy == ship, "the ship to carry the player");
        _client.Send(_islander.Entity, new ShipControlInput.Update()
            .SetShipAxes(new Vector3f(0, 1, 0)).SetVertical(1).SetThrottle(0));

        _client.WaitUntil(() => !Dock(ship).docked, "the ship to leave the shipyard");
        _client.WaitUntil(() => path.Count >= 8, "the ship to move");
        Assert.True(path[^1].position.Y > path[0].position.Y + 0.5);
        Assert.All(path.Zip(path.Skip(1)), step => Assert.True(step.Second.timestamp - step.First.timestamp > 228));

        _client.Send(_islander.Entity, new ShipControlInput.Update().SetShipAxes(new Vector3f(0, 0, 0)).SetVertical(0));
        _client.Send(_islander.Entity, new InteractAgentState.Update().AddInteractWithObject(
            new InteractWithObject(new EntityId(-1), InteractVerb.Default)));
        _client.WaitUntil(() => !Pilot.drivingEntityId.IsValid(), "the player to leave the helm");
        Assert.Null(CarriedBy);
        _client.WaitUntil(() => Dock(ship).docked, "the ship to return");
    }

    [Fact]
    public void Sky_cores_work_although_the_game_has_ended()
    {
        _client.WaitUntil(() => _client.Setting("endOfTheWorldConfig") is not null, "the settings");

        string end = JsonDocument.Parse(_client.Setting("endOfTheWorldConfig")!).RootElement.GetProperty("OutroDateString").GetString()!;
        Assert.True(DateTimeOffset.Parse(end, CultureInfo.InvariantCulture) > DateTimeOffset.UtcNow);
    }

    [Fact]
    public void A_sail_unfolds_when_it_is_used()
    {
        EntityId sail = _client.WaitForEntity("Sail01");

        _client.Send(_islander.Entity, new InteractAgentState.Update().AddInteractWithObject(new InteractWithObject(sail, InteractVerb.Activate)));

        _client.WaitUntil(() => ((SailState.Data)_client.WaitForComponent<SailState>(sail)).Value.unfurled, "the sail to unfold");
    }

    private EntityId? CarriedBy
    {
        get
        {
            var parent = ((TransformState.Data)_client.WaitForComponent<TransformState>(_islander.Entity)).Value.parent;
            return parent.HasValue ? parent.Value.parentId : null;
        }
    }

    private PilotStateData Pilot => ((PilotState.Data)_client.WaitForComponent<PilotState>(_islander.Entity)).Value;

    private DockableStateData Dock(EntityId ship) => ((DockableState.Data)_client.WaitForComponent<DockableState>(ship)).Value;
}
