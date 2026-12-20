using System.Text.Json;
using Bossa.Travellers.Items;
using Bossa.Travellers.Player;
using Bossa.Travellers.Scanning;
using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Scanning;
using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.GameSchema;

internal sealed class ScannerProtocol(ScannedDatabanks databanks) : IScannerProtocol
{
    public IReadOnlyList<Scan> ReadScans(ComponentPayload update)
    {
        var scanner = (ScannerToolPlayerState.Update)ComponentCodec.DeserializeUpdate(update.Id.Value, update.Data);
        return [.. scanner.scanEntityEvent.Select(scan => new Scan(scan.entityId.ToDomain(), scan.scanCoordinates.ToPosition()))];
    }

    public IReadOnlyList<ComponentPayload> Describe(PlayerEntity player, ScanReport report) =>
        [Payload.Of(new PlayerPropertiesState.Update().SetProperties(databanks.PropertiesOf(player))), AnswerOf(player.Knowledge, report)];

    private static ComponentPayload AnswerOf(Knowledge knowledge, ScanReport report)
    {
        string text = ToJson(report.Text);
        KnowledgeServerState.Update update = new KnowledgeServerState.Update()
            .SetKnowledge(knowledge.Points)
            .SetLifetimeKnowledge(knowledge.LifetimePoints);
        return Payload.Of(report.Outcome switch
        {
            ScanOutcome.Learned => update.AddKnowledgeGainScanResponse(new KnowledgeGainScanResponse(text, report.KnowledgeGained)),
            ScanOutcome.AlreadyKnown => update.AddRepeatedScanResponse(new RepeatedScanResponse(text)),
            _ => update.AddPureDataScanResponse(new PureDataScanResponse(text)),
        });
    }

    private static string ToJson(ScanText text) => JsonSerializer.Serialize(new { title = text.Title, description = text.Description });
}
