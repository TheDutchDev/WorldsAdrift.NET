using System.Text.Json;
using Bossa.Travellers.Alliance;
using Bossa.Travellers.Crew;
using Bossa.Travellers.Social;
using Improbable.Collections;
using WorldsAdrift.Application.Characters;
using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Socialising;
using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.Social;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.GameSchema.Social;

internal sealed class SocialProtocol(CharacterService characters) : ISocialProtocol
{
    public static Option<string> Optional(string? text) => text is null ? new Option<string>() : new Option<string>(text);

    public static long StartOf(DateTimeOffset? cooldown) => cooldown?.ToUnixTimeMilliseconds() ?? 0;

    public IReadOnlyList<ComponentPayload> DescribeAffiliation(PlayerEntity player) =>
    [
        Payload.Of(new AllianceNameState.Update().SetAllianceName(Optional(player.Affiliation.AllianceName))),
        Payload.Of(new AllianceAndCrewWorkerState.Update()
            .SetAllianceUid(Optional(player.Affiliation.Alliance))
            .SetCrewUid(Optional(player.Affiliation.Crew))),
        Payload.Of(new CrewMembershipState.Update().SetCurrentCrewLeaderId(player.Affiliation.CrewLeader ?? player.Character.Uid.Value)),
    ];

    public ComponentPayload Deliver(SocialNews news)
    {
        CrewOrAllianceNotification notification = new(JsonSerializer.Serialize(MessageOf(news), JsonSerializerOptions.Web));
        return news.Group.Kind == GroupKind.Crew
            ? CommandCodec.RequestOf(new CrewClientState.Commands.CrewNotification.Request(notification))
            : CommandCodec.RequestOf(new AllianceClientState.Commands.AllianceNotification.Request(notification));
    }

    public bool IsBeaconRequest(ComponentPayload command) =>
        command.Id.Value == SocialWorkerRelay.ComponentId
        && CommandCodec.DeserializeRequest(command) is SocialWorkerRelay.Commands.RelayMessage.Request
        {
            Value.type: SocialRelayMessageType.CrewBeaconTeleportRequest,
        };

    public ComponentPayload ConfirmBeacon() =>
        CommandCodec.ResponseOf(new SocialWorkerRelay.Commands.RelayMessage.Response(new Option<string>()));

    public ComponentPayload DescribeBeacon(PlayerEntity player) =>
        Payload.Of(new CrewBeaconNotifier.Update().SetCooldownStartTime(StartOf(player.LastBeacon)));

    /// <summary>With an application, the client expects the applicant as the inviter too.</summary>
    private PubSubMessage MessageOf(SocialNews news) => new(
        Guid.NewGuid().ToString(),
        news.Group.Kind == GroupKind.Crew ? "crew" : "alliance",
        news.Kind.ToString(),
        new ChangeList(
            news.Group.Uid,
            news.Group.Name,
            Named(news.Group.Leader),
            news.Removed is { } removed ? Named(removed) : null,
            news.Request is { } invited ? Named(invited.Character) : null,
            news.Request is { } request ? Named(request.Sender) : null));

    private NamedCharacter Named(CharacterUid character) => new(character.Value, characters.NameOf(character) ?? string.Empty);
}
