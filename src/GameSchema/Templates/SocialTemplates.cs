using Bossa.Travellers.Alliance;
using Bossa.Travellers.Crew;
using Bossa.Travellers.Player;
using Bossa.Travellers.Social;
using Bossa.Travellers.World;
using Improbable.Collections;
using WorldsAdrift.Domain.Social;
using WorldsAdrift.Domain.World;
using WorldsAdrift.GameSchema.Social;
using GameEntityId = Improbable.EntityId;

namespace WorldsAdrift.GameSchema.Templates;

/// <summary>Chat, crews, alliances and quests.</summary>
internal sealed class SocialTemplates : IComponentTemplates
{
    public void AddTo(ComponentTemplateCatalog catalog)
    {
        AddChat(catalog);
        AddCrew(catalog);
        catalog.AddForClient((PlayerEntity player) => QuestProtocol.StateOf(player.Quests));
        catalog.Add((PlayerEntity _) => new PlayerQuestRequestState.Data());
        catalog.AddForClient((PlayerEntity _) => new PlayerFeedbackState.Data());
    }

    private static void AddChat(ComponentTemplateCatalog catalog)
    {
        catalog.Add((PlayerEntity player) => new ChatListener.Data(owner: player.Character.Uid.Value));
        catalog.AddForClient((PlayerEntity _) => new ChatSpeaker.Data());
        catalog.AddForClient((PlayerEntity _) => new NewChatListener.Data());

        // The server passes messages on itself. The client only needs an entity to address them to.
        catalog.Add((PlayerEntity player) => new NewChatSpeaker.Data(relayId: player.Id.ToGame()));
        catalog.Add((PlayerEntity player) => new PlayerOnlineList.Data(onlinePlayerUids: [player.Character.Uid.Value]));
    }

    private static void AddCrew(ComponentTemplateCatalog catalog)
    {
        catalog.Add((PlayerEntity player) => new CrewMembershipState.Data(
            playerId: player.Character.Uid.Value,
            name: player.Character.Name ?? string.Empty,
            currentCrewLeaderId: player.Affiliation.CrewLeader ?? player.Character.Uid.Value,
            crewMembers: [],
            invitesReceived: [],
            numSlots: Crew.Capacity,
            beaconCoolDown: 0));
        catalog.AddForClient((PlayerEntity _) => new CrewClientInterfaceState.Data());
        catalog.Add((PlayerEntity player) => new CrewBeaconNotifier.Data(SocialProtocol.StartOf(player.LastBeacon)));
        catalog.AddForClient((PlayerEntity player) => new AllianceClientState.Data(MemberOf(player), new Option<AllianceDetails>()));
        catalog.AddForClient((PlayerEntity player) => new CrewClientState.Data(MemberOf(player), new Option<CrewDetails>()));
    }

    private static MemberDetails MemberOf(PlayerEntity player) =>
        new(player.Id.ToGame(), player.Character.Uid.Value, player.Character.Name ?? string.Empty);
}
