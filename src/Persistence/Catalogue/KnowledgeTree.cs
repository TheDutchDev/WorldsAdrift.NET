using WorldsAdrift.Domain.Characters;

namespace WorldsAdrift.Persistence.Catalogue;

public sealed class KnowledgeTree : IKnowledgeTree
{
    private readonly Dictionary<string, KnowledgeNode> _nodes =
        CatalogueFile.Read<KnowledgeNode>("knowledge.json").ToDictionary(node => node.Id);

    public IReadOnlyCollection<KnowledgeNode> Nodes => _nodes.Values;

    public KnowledgeNode? Find(string id) => _nodes.GetValueOrDefault(id);
}
