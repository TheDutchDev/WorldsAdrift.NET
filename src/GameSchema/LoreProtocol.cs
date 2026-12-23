using System.Globalization;
using Bossa.Travellers.Player;
using Improbable.Collections;
using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Knowing;
using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.World.Lore;
using ClientPiece = Bossa.Travellers.Player.LorePiece;
using LorePiece = WorldsAdrift.Domain.World.Lore.LorePiece;

namespace WorldsAdrift.GameSchema;

internal sealed class LoreProtocol : ILoreProtocol
{
    /// <summary>Between the title and the number in the ids that the client gets.</summary>
    private const char Separator = '#';

    public static Improbable.Collections.List<string> IdsOf(Knowledge knowledge) => [.. knowledge.Lore.Select(ToClient)];

    public IReadOnlyList<LoreId> ReadQuestions(ComponentPayload update) =>
        [.. ((LorePiecesCollectorClientState.Update)ComponentCodec.DeserializeUpdate(update.Id.Value, update.Data))
            .requestLorePieces.SelectMany(request => request.ids).Select(ToDomain).OfType<LoreId>()];

    public ComponentPayload Describe(IReadOnlyCollection<LorePiece> pieces) =>
        Payload.Of(new LorePiecesCollectorGsimState.Update().AddRequestLorePiecesDataResponse(ToClient(pieces)));

    public ComponentPayload DescribeCollected(Knowledge knowledge, LorePiece piece) => Payload.Of(new LorePiecesCollectorGsimState.Update()
        .SetKnownLore(IdsOf(knowledge))
        .AddRequestLorePiecesDataResponse(ToClient([piece])));

    private static RequestLorePiecesDataResponse ToClient(IReadOnlyCollection<LorePiece> pieces)
    {
        Map<string, ClientPiece> texts = [];
        foreach (LorePiece piece in pieces)
        {
            texts[ToClient(piece.Id)] = new ClientPiece(piece.Id.Title, piece.Id.Number, piece.PiecesInSet, piece.Text);
        }

        return new RequestLorePiecesDataResponse(texts);
    }

    private static string ToClient(LoreId id) => string.Create(CultureInfo.InvariantCulture, $"{id.Title}{Separator}{id.Number}");

    private static LoreId? ToDomain(string id)
    {
        int end = id.LastIndexOf(Separator);
        return end >= 0 && int.TryParse(id.AsSpan(end + 1), CultureInfo.InvariantCulture, out int number) ? new LoreId(id[..end], number) : null;
    }
}
