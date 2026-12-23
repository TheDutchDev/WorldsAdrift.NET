using Bossa.Travellers.Controls;
using Bossa.Travellers.Interact;
using Bossa.Travellers.Inventory;
using Bossa.Travellers.Player;
using Bossa.Travellers.Ship;
using Improbable;
using Improbable.Math;
using WorldsAdrift.Domain.Ships;

namespace WorldsAdrift.EndToEnd;

public sealed class GunTests : IAsyncLifetime
{
    private readonly RunningServer _server = new(directory =>
        StoredDinghy.Write(directory, attached: [ShipPartKind.Core, ShipPartKind.Cannon]));
    private WorldClient _client = null!;
    private Islander _islander = null!;

    public async Task InitializeAsync()
    {
        _client = _server.EnterWorld(await _server.VisitLobby("Ayla"));
        _islander = new Islander(_client);
        _client.WaitForAuthority<TurretControlInput>(_islander.Entity);
    }

    public Task DisposeAsync()
    {
        _client.Dispose();
        _server.Dispose();
        return Task.CompletedTask;
    }

    [Fact]
    public void A_cannon_shell_flies_until_it_hits_something()
    {
        EntityId cannon = _client.WaitForEntity("ModularCannon");
        List<ProjectileHit> hits = [];
        _client.OnUpdate<ProjectileState>(update => hits.AddRange(((ProjectileState.Update)update).projectileHit));
        int shells = ShellsIn(cannon);

        _client.Send(_islander.Entity, new InteractAgentState.Update().AddInteractWithObject(new InteractWithObject(cannon, InteractVerb.Man)));
        _client.WaitUntil(() => Pilot.controlEntityId == cannon && Pilot.controlType == ControlVehicleType.Turret, "the player to man the cannon");
        _client.Send(_islander.Entity, new TurretControlInput.Update().SetLookAt(new Coordinates(0, -500, 500)).AddShoot(default));

        EntityId shell = _client.WaitForEntity("cannonball01");
        Assert.Equal(cannon, ((ProjectileState.Data)_client.WaitForComponent<ProjectileState>(shell)).Value.source);
        _client.WaitUntil(() => hits.Count > 0, "the shell to hit");
        Assert.True(((TurretState.Data)_client.WaitForComponent<TurretState>(cannon)).Value.pitch > 10);
        Assert.Equal(shells - 1, ShellsIn(cannon));
        _client.WaitUntil(() => !_client.Prefabs.ContainsKey(shell), "the shell to disappear");
    }

    private PilotStateData Pilot => ((PilotState.Data)_client.WaitForComponent<PilotState>(_islander.Entity)).Value;

    private int ShellsIn(EntityId cannon) =>
        ((InventoryState.Data)_client.WaitForComponent<InventoryState>(cannon)).Value.inventoryList.Sum(item => item.amount);
}
