using System.Text.Encodings.Web;
using System.Text.Json;
using WorldsAdrift.Domain.Characters;

namespace WorldsAdrift.GameSchema;

/// <summary>The prices in the knowledge tree, as the client's JSON. Without it, the client uses the older prices in its own files.</summary>
internal static class KnowledgeGraph
{
    /// <summary>The client garbles escaped characters in this JSON.</summary>
    private static readonly JsonSerializerOptions Unescaped = new() { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

    public static string Of(IKnowledgeTree tree) => JsonSerializer.Serialize(new
    {
        unlockedByDefault = PricesOf(tree.Nodes.Where(node => node.Parents.Count == 0)),
        unlockedByOtherNodes = PricesOf(tree.Nodes.Where(node => node.Parents.Count > 0)),
        unlockedByLifetimeKnowledge = new { schematics = new Dictionary<string, int>() },
    }, Unescaped);

    private static Dictionary<string, object> PricesOf(IEnumerable<KnowledgeNode> nodes) =>
        nodes.ToDictionary(node => node.Id, node => (object)new { knowledgeCost = node.Cost });
}
