using Bossa.Travellers.Items;
using Bossa.Travellers.Player;
using Bossa.Travellers.Scanning;
using Improbable;
using Improbable.Math;

namespace WorldsAdrift.EndToEnd;

/// <summary>Gathers knowledge from databanks, and spends it.</summary>
public sealed class Scholar
{
    private readonly WorldClient _client;
    private readonly EntityId _player;

    public Scholar(WorldClient client)
    {
        _client = client;
        _player = client.WaitForEntity("Traveller");
        client.WaitForAuthority<KnowledgeClientState>(_player);
    }

    public KnowledgeServerStateData Knowledge =>
        ((KnowledgeServerState.Data)_client.WaitForComponent<KnowledgeServerState>(_player)).Value;

    public IList<string> LearnedSchematics =>
        ((SchematicsLearnerClientState.Data)_client.WaitForComponent<SchematicsLearnerClientState>(_player)).Value.learnedSchematics;

    public void ScanDatabanks(int count)
    {
        _client.WaitUntil(() => Databanks.Count() >= count, "the databanks");
        foreach (EntityId databank in Databanks.Take(count).ToArray())
        {
            int before = Knowledge.knowledge;
            _client.Send(_player, new ScannerToolPlayerState.Update().AddScanEntityEvent(
                new ScanEntityEvent(databank, new Coordinates(0, 0, 0), string.Empty)));
            _client.WaitUntil(() => Knowledge.knowledge > before, "knowledge");
        }
    }

    public KnowledgeUseResponseType Buy(string node)
    {
        KnowledgeUseResponseType? answer = null;
        _client.OnUpdate<KnowledgeServerState>(update => answer =
            ((KnowledgeServerState.Update)update).knowledgeUseResponse.Select(response => (KnowledgeUseResponseType?)response.response)
                .FirstOrDefault() ?? answer);
        _client.Send(_player, new KnowledgeClientState.Update().AddUseNode(new UseNode(node)));
        _client.WaitUntil(() => answer is not null, $"the answer about {node}");
        return answer!.Value;
    }

    private IEnumerable<EntityId> Databanks =>
        _client.Prefabs.Where(entity => entity.Value == "DataBank_001").Select(entity => entity.Key);
}
