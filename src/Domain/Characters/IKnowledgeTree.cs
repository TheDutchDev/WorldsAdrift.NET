namespace WorldsAdrift.Domain.Characters;

public interface IKnowledgeTree
{
    IReadOnlyCollection<KnowledgeNode> Nodes { get; }

    KnowledgeNode? Find(string id);
}
