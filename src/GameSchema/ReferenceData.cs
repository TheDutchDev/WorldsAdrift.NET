using System.IO.Compression;
using System.Text.Json;
using Bossa.Travellers.Refdata;
using WorldsAdrift.Application.World;
using WorldsAdrift.Domain.Crafting;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.GameSchema.Crafting;
using WorldsAdrift.GameSchema.Items;

namespace WorldsAdrift.GameSchema;

/// <summary>The client asks for compressed data, so the uncompressed fields stay empty.</summary>
internal sealed class ReferenceData(IItemCatalog items, ISchematicCatalog schematics) : IReferenceData
{
    private static readonly Dictionary<string, string> NoDescriptions = [];

    public ComponentPayload Answer { get; } = Payload.Of(new ReferenceDataState.Update()
        .AddInventoryDataSent(new SendInventoryData(
            string.Empty, Compress(Gauntlet.Modes.Concat(items.Types.Select(ItemDescription.Of)))))
        .AddScrapItemDescriptionsSent(new SendScrapItemsDescriptions([], Compress(NoDescriptions)))
        .AddSteamInvBundlesDescriptionsSent(new SendSteamInventoryBundlesDescriptions([], Compress(NoDescriptions)))
        .AddResourceDescriptionsSent(new SendResourceDescriptions(
            [], Compress(items.Types.ToDictionary(type => type.Id, type => type.Description))))
        .AddSchematicDataSent(new SendSchematicData(
            string.Empty, Compress(schematics.Schematics.ToDictionary(schematic => schematic.Id, SchematicDescription.Of)))));

    private static byte[] Compress<T>(T value)
    {
        using MemoryStream compressed = new();
        using (GZipStream gzip = new(compressed, CompressionLevel.Optimal))
        {
            JsonSerializer.Serialize(gzip, value, JsonSerializerOptions.Web);
        }

        return compressed.ToArray();
    }
}
