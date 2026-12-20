using Bossa.Travellers.Materials;
using Bossa.Travellers.Salvaging;
using Improbable;
using Improbable.Corelibrary.Transforms;
using Improbable.Math;

namespace WorldsAdrift.EndToEnd;

public sealed class FallingTests : IDisposable
{
    private const string Pod = "Egg";
    private const string Tree = "treepalm3";

    private readonly RunningServer _server = new();

    public void Dispose() => _server.Dispose();

    [Fact]
    public async Task A_fuel_pod_that_is_shot_loose_rolls_down_the_island()
    {
        using WorldClient client = _server.EnterWorld(await _server.VisitLobby("Ayla"));
        EntityId pod = client.WaitForEntity(Pod);
        double start = HeightOf(client, pod);

        Shoot(client, pod);

        client.WaitUntil(() => HeightOf(client, pod) < start - 1, "the pod to fall");
    }

    [Fact]
    public async Task The_top_of_a_tree_falls_when_it_is_cut()
    {
        using WorldClient client = _server.EnterWorld(await _server.VisitLobby("Ayla"));
        EntityId tree = client.WaitForEntity(Tree);
        int whole = SectionsOf(client, tree);
        EntityId player = client.WaitForEntity("Traveller");
        client.WaitForAuthority<TreeCutterState>(player);

        client.Send(player, new TreeCutterState.Update().SetTreeEntityId(tree).SetSectionId(1).SetAboveOrBelow(true));
        Shoot(client, tree);
        client.WaitUntil(() => client.Prefabs.Any(entity => entity.Key.Id > player.Id && entity.Value == Tree), "the top of the tree");

        EntityId top = client.Prefabs.Single(entity => entity.Key.Id > player.Id && entity.Value == Tree).Key;
        Assert.Equal(whole & ~0b11, SectionsOf(client, top));
        client.WaitUntil(() => SectionsOf(client, tree) == (whole & 0b11), "the tree to lose its top");
        TransformStateData start = PlaceOf(client, top);
        client.WaitUntil(() => PlaceOf(client, top).localRotation.quaternion != start.localRotation.quaternion, "the top to topple");
    }

    private static void Shoot(WorldClient client, EntityId target)
    {
        EntityId player = client.WaitForEntity("Traveller");
        client.WaitForAuthority<MultitoolSalvagerState>(player);
        client.Send(player, new MultitoolSalvagerState.Update().AddShotEvent(
            new ShotEvent(target, new Coordinates(0, 0, 0), new Vector3d(0, 0, 1))));
    }

    private static int SectionsOf(WorldClient client, EntityId tree) =>
        ((TreeFSimState.Data)client.WaitForComponent<TreeFSimState>(tree)).Value.sectionMask;

    private static double HeightOf(WorldClient client, EntityId entity) =>
        PlaceOf(client, entity).localPosition.fixedPointValues[1] / 4096.0;

    private static TransformStateData PlaceOf(WorldClient client, EntityId entity) =>
        ((TransformState.Data)client.WaitForComponent<TransformState>(entity)).Value;
}
