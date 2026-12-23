using System.Text.Json;
using Bossa.Travellers.Alliance;
using Bossa.Travellers.Analytics;
using Bossa.Travellers.Ecs;
using Bossa.Travellers.Player;
using Bossa.Travellers.Social;
using Improbable.Collections;
using WorldsAdrift.Application.Characters;
using WorldsAdrift.Domain.World;
using WorldsAdrift.GameSchema.Social;

namespace WorldsAdrift.GameSchema.Templates;

internal sealed class IdentityTemplates(PlayerProperties properties) : IComponentTemplates
{
    /// <summary>The key under which the client looks for the character's appearance.</summary>
    private const string AppearanceKey = "bossaNetCharacterData";

    public void AddTo(ComponentTemplateCatalog catalog)
    {
        catalog.Add((PlayerEntity _) => new Blueprint.Data("Player"));
        catalog.Add((PlayerEntity player) => new PlayerName.Data(
            name: player.Character.Name ?? string.Empty,
            playerId: player.Character.Uid.Value,
            characterUid: player.Character.Uid.Value,
            bossaNetGameClientToken: string.Empty,
            bossaId: player.Character.Uid.Value));
        catalog.Add((PlayerEntity player) => new PlayerPropertiesState.Data(
            properties.Of(player),
            customisation: new Map<string, string> { [AppearanceKey] = JsonSerializer.Serialize(ClientCharacter.From(player.Character)) },
            ownedAppIds: [],
            observerCamMode: false));
        catalog.AddForClient((PlayerEntity _) => new PlayerPropertiesClientState.Data());
        catalog.AddForClient((PlayerEntity _) => new CustomisationSenderState.Data());
        catalog.Add((PlayerEntity _) => new PlayerPermissionsState.Data(Role.NonAdmin));
        catalog.Add((PlayerEntity player) => new NewPlayerState.Data(isNewPlayer: !player.HasLeftHaven));
        catalog.Add((PlayerEntity player) => new AllianceNameState.Data(SocialProtocol.Optional(player.Affiliation.AllianceName)));
        catalog.Add((PlayerEntity player) => new AllianceAndCrewWorkerState.Data(
            SocialProtocol.Optional(player.Affiliation.Alliance), SocialProtocol.Optional(player.Affiliation.Crew)));
        catalog.Add((PlayerEntity _) => new SocialWorkerId.Data("local"));
        catalog.Add((PlayerEntity player) => new PlayerAnalyticsState.Data(
            analyticsUserId: player.Character.Uid.Value,
            sessionId: string.Empty,
            analyticsEnabled: false,
            platform: "unity",
            eventLog: [],
            defaultPayload: string.Empty,
            eventLogEnabled: false));
    }
}
