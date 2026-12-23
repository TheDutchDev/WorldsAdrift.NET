using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.Items;

namespace WorldsAdrift.Domain.World;

/// <summary>What has to be remembered about a bag that someone lost.</summary>
public sealed record StoredBag(CharacterUid Owner, WorldPosition Position, IReadOnlyList<Item> Contents);
