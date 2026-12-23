using WorldsAdrift.Application.Social;
using WorldsAdrift.Application.World.Inventories;
using WorldsAdrift.Application.World.Questing;
using WorldsAdrift.Application.World.Scanning;
using WorldsAdrift.Application.World.Shipbuilding;
using WorldsAdrift.Application.World.Socialising;
using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.Ships;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World;

/// <summary>Puts a player together from everything that was saved about the character.</summary>
public sealed class PlayerFactory(
    PlayerInventories inventories,
    IKnowledgeRepository knowledge,
    IHullDesignRepository hullDesigns,
    IHullCatalog hulls,
    IQuestRepository quests,
    INoteRepository notes,
    SocialService social,
    CrewBeacon beacon,
    Tutorial tutorial,
    ShipLessons lessons)
{
    public PlayerEntity Create(EntityId id, Character character, WorldPosition arrival, bool hasLeftHaven)
    {
        PlayerEntity player = new(
            id,
            character,
            arrival,
            inventories.Load(character),
            knowledge.Find(character.Uid) ?? tutorial.FirstKnowledge(),
            hullDesigns.Find(character.Uid) ?? new HullDesigns(hulls.StandardDesigns))
        {
            HasLeftHaven = hasLeftHaven,
            Quests = Tutorial.Resume(quests.Find(character.Uid) ?? QuestLog.Empty),
            Notes = notes.Find(character.Uid) ?? new Dictionary<string, string>(),
            Affiliation = social.AffiliationOf(character.Uid),
            LastBeacon = beacon.LastUseBy(character.Uid),
        };
        if (hasLeftHaven)
        {
            tutorial.Conclude(player);
        }

        player.Quests = lessons.Skip(player);

        return player;
    }
}
