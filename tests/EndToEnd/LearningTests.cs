using System.Text.Json;
using Bossa.Travellers.Craftingstation;
using Bossa.Travellers.Items;
using Bossa.Travellers.Player;
using Bossa.Travellers.Scanning;
using Improbable;
using Improbable.Math;

namespace WorldsAdrift.EndToEnd;

public sealed class LearningTests : IDisposable
{
    private readonly RunningServer _server = new();

    public void Dispose() => _server.Dispose();

    [Fact]
    public async Task Knowledge_buys_schematics_that_are_remembered()
    {
        LobbyVisit visit = await _server.VisitLobby("Ayla");
        using (WorldClient client = _server.EnterWorld(visit))
        {
            EntityId player = client.WaitForEntity("Traveller");
            client.WaitForAuthority<KnowledgeClientState>(player);
            foreach (EntityId databank in TwoDatabanks(client))
            {
                int before = KnowledgeOf(client, player).knowledge;
                client.Send(player, new ScannerToolPlayerState.Update().AddScanEntityEvent(
                    new ScanEntityEvent(databank, new Coordinates(0, 0, 0), string.Empty)));
                client.WaitUntil(() => KnowledgeOf(client, player).knowledge > before, "knowledge");
            }

            Assert.Equal(KnowledgeUseResponseType.NodeLocked, Buy(client, player, "Shipbuilding"));
            Assert.Equal(KnowledgeUseResponseType.Success, Buy(client, player, "RevivalChamberInterface"));
            Assert.Equal(KnowledgeUseResponseType.Success, Buy(client, player, "Shipbuilding"));
            Assert.Equal(KnowledgeUseResponseType.Success, Buy(client, player, "EnginesRootSchematic"));
            Check(client, player);
        }

        using WorldClient returned = _server.EnterWorld(visit);
        Check(returned, returned.WaitForEntity("Traveller"));
    }

    private static void Check(WorldClient client, EntityId player)
    {
        Assert.Equal((2 * RunningServer.KnowledgePerDatabank) - 100 - 20 - 150, KnowledgeOf(client, player).knowledge);
        Assert.Equal(1, KnowledgeOf(client, player).knowledgeNodeUses["Shipbuilding"]);
        IList<string> learned = ((SchematicsLearnerClientState.Data)client.WaitForComponent<SchematicsLearnerClientState>(player))
            .Value.learnedSchematics;
        Assert.Contains("basicHelm", learned);

        JsonElement engine = JsonDocument.Parse(learned.Single(schematic => schematic.StartsWith('{'))).RootElement;
        Assert.Equal("CraftingStation", engine.GetProperty("category").GetString());
        Assert.Equal(["Body", "Head", "Prop"], engine.GetProperty("modules").EnumerateObject().Select(module => module.Name).Order());
        Assert.Equal(4, engine.GetProperty("baseStats").EnumerateObject().Count());
    }

    private static KnowledgeUseResponseType Buy(WorldClient client, EntityId player, string node)
    {
        KnowledgeUseResponseType? answer = null;
        client.OnUpdate<KnowledgeServerState>(update => answer =
            ((KnowledgeServerState.Update)update).knowledgeUseResponse.Select(response => (KnowledgeUseResponseType?)response.response)
                .FirstOrDefault() ?? answer);
        client.Send(player, new KnowledgeClientState.Update().AddUseNode(new UseNode(node)));
        client.WaitUntil(() => answer is not null, $"the answer about {node}");
        return answer!.Value;
    }

    private static IReadOnlyList<EntityId> TwoDatabanks(WorldClient client)
    {
        client.WaitUntil(() => Databanks(client).Count > 1, "two databanks");
        return Databanks(client)[..2];
    }

    private static List<EntityId> Databanks(WorldClient client) =>
        [.. client.Prefabs.Where(entity => entity.Value == "DataBank_001").Select(entity => entity.Key)];

    private static KnowledgeServerStateData KnowledgeOf(WorldClient client, EntityId player) =>
        ((KnowledgeServerState.Data)client.WaitForComponent<KnowledgeServerState>(player)).Value;
}
