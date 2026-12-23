using Bossa.Travellers.Creatures;
using Bossa.Travellers.Motion;
using Bossa.Travellers.Salvaging;
using Bossa.Travellers.Shooting;
using Bossa.Travellers.Weather;
using Improbable;
using Improbable.Corelib.Math;
using Improbable.Corelibrary.Transforms;
using Improbable.Math;

namespace WorldsAdrift.EndToEnd;

public sealed class CreatureTests : IDisposable
{
    private readonly RunningServer _server = new();

    [Theory]
    [InlineData("MantaRay")]
    [InlineData("Beetle")]
    public async Task Creatures_fly_around(string prefab)
    {
        using WorldClient client = _server.EnterWorld(await _server.VisitLobby("Ayla"));
        EntityId creature = client.WaitForEntity(prefab);
        long[] before = PlaceOf(client, creature);

        client.WaitUntil(() => !PlaceOf(client, creature).SequenceEqual(before), "the creature to move");

        Assert.False(((MortalityState.Data)client.WaitForComponent<MortalityState>(creature)).Value.isDead);
        Assert.True(((AnimationControllerFSIMState.Data)client.WaitForComponent<AnimationControllerFSIMState>(creature)).Value.flying);
    }

    [Fact]
    public async Task A_pistol_hurts_them()
    {
        using WorldClient client = _server.EnterWorld(await _server.VisitLobby("Ayla"));
        Islander islander = new(client);
        EntityId creature = client.WaitForEntity("Beetle");
        client.WaitForAuthority<ShotValidationRequestState>(islander.Entity);
        float healthy = HealthOf(client, creature);

        islander.Hold("pistol");
        islander.StandBy(creature);
        client.Send(islander.Entity, new ShotValidationRequestState.Update().AddRequest(new ShotValidationRequest(
            islander.Entity,
            new RelativeLocation(creature, new Vector3f(0, 0, 0), Quaternion.Identity),
            default,
            distance: 30,
            RangedWeaponTypes.Pistol,
            damageMultiplier: 1)));

        client.WaitUntil(() => HealthOf(client, creature) < healthy, "the creature to be hurt");
    }

    [Fact]
    public async Task Clients_know_the_wind()
    {
        using WorldClient client = _server.EnterWorld(await _server.VisitLobby("Ayla"));

        WeatherCellStateData weather = ((WeatherCellState.Data)client.WaitForComponent<WeatherCellState>(client.WaitForEntity("WeatherCell"))).Value;

        Assert.InRange(weather.wind.Z, -3, -1);
    }

    /// <summary>The client fails at salvaging something that is made of nothing.</summary>
    [Fact]
    public async Task They_are_made_of_meat()
    {
        using WorldClient client = _server.EnterWorld(await _server.VisitLobby("Ayla"));

        SalvageAndRepairStateData condition = ((SalvageAndRepairState.Data)client.WaitForComponent<SalvageAndRepairState>(client.WaitForEntity("Beetle"))).Value;

        Assert.Equal("thuntomiteMeat", Assert.Single(condition.originalMaterials).rawMaterial.materialTypeId);
    }

    private static float HealthOf(WorldClient client, EntityId creature) =>
        ((HealthState.Data)client.WaitForComponent<HealthState>(creature)).Value.currentHealth.Value;

    public void Dispose() => _server.Dispose();

    private static long[] PlaceOf(WorldClient client, EntityId entity) =>
        [.. ((TransformState.Data)client.WaitForComponent<TransformState>(entity)).Value.localPosition.fixedPointValues];
}
