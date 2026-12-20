using Bossa.Travellers.Materials;
using Bossa.Travellers.Salvaging;
using Improbable;
using Improbable.Corelibrary.Transforms;
using Improbable.Math;
using Microsoft.Extensions.DependencyInjection;
using WorldsAdrift.Domain.World;
using EntityId = Improbable.EntityId;
using Quaternion = Improbable.Corelib.Math.Quaternion;

namespace WorldsAdrift.EndToEnd;

public sealed class PhysicsProgramTests : IDisposable
{
    private readonly RunningServer _server = new();

    public void Dispose() => _server.Dispose();

    [Fact]
    public async Task The_physics_program_fells_the_tree_a_player_shoots()
    {
        using WorldClient physics = WorldClient.ForPhysics(_server.Address);
        using WorldClient client = _server.EnterWorld(await _server.VisitLobby("Ayla"));
        EntityId player = client.WaitForEntity("Traveller");
        EntityId tree = client.WaitForEntity("treepalm3");
        physics.WaitUntil(() => physics.Prefabs.ContainsKey(tree), "the tree");
        Assert.True(physics.HasAuthority<TreeFSimState>(tree));
        TreeSectionIsCut? order = null;
        physics.OnUpdate<TreeState>(update => order = ((TreeState.Update)update).treeSectionIsCut.Cast<TreeSectionIsCut?>().FirstOrDefault() ?? order);

        client.Send(player, new TreeCutterState.Update().SetTreeEntityId(tree).SetSectionId(2).SetAboveOrBelow(true));
        client.Send(player, new MultitoolSalvagerState.Update().AddShotEvent(new ShotEvent(tree, new Coordinates(0, 0, 0), new Vector3d(0, 0, 1))));
        physics.WaitUntil(() => order is not null, "the order to cut");

        Assert.Equal((tree, player, 2, true), (order!.Value.treeEntityId, order.Value.salvagerId, order.Value.sectionId, order.Value.above));

        int existing = _server.Services.GetRequiredService<GameWorld>().Entities.Count;
        client.WaitUntil(() => client.Prefabs.Count == existing, "the rest of the island");
        HashSet<EntityId> known = [.. client.Prefabs.Keys];
        physics.Send(tree, new TreeFSimState.Update().SetSectionMask(0b11).AddSpawnNewTreeBit(
            new SpawnNewTreeBit(new Coordinates(1, 2, 3), new Quaternion(1, 0, 0, 0), 0b100, 1, player, new Vector3d(0, 0, 0), new Vector3d(0, 0, 0))));
        client.WaitUntil(() => client.Prefabs.Any(entity => !known.Contains(entity.Key) && entity.Value == "treepalm3"), "the part that fell off");

        EntityId piece = client.Prefabs.Single(entity => !known.Contains(entity.Key)).Key;
        physics.WaitForAuthority<TransformState>(piece);
        Assert.False(physics.HasAuthority<TransformState>(tree));
    }
}
