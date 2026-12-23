using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.Crafting;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Questing;

/// <summary>What the quests on the island for new players take for granted, and what players have when they are done with it.</summary>
public sealed class Tutorial(IItemCatalog items, ISchematicCatalog schematics)
{
    /// <summary>In the client: escape the crash site, craft a scanner, unlock the revivers, enter the revival chamber.</summary>
    private static readonly int[] Quests = [100, 101, 104, 105];

    /// <summary>In the client: craft a scanner and wear it, unlock the revivers, learn shipbuilding, craft a torch, eat.</summary>
    private static readonly WindowSteps[] InWindows =
        [new(101, 3, 5), new(101, 7, 7), new(104, 2, 3), new(110, 2, 3), new(120, 2, 7), new(130, 2, 2)];

    /// <summary>
    /// All windows are closed when a player comes back. The client would show the hints for an open one in the wrong place, and
    /// not tell how to open it again.
    /// </summary>
    public static QuestLog Resume(QuestLog quests) => quests with
    {
        Running = [.. quests.Running.Select(progress => InWindows.FirstOrDefault(steps => steps.Contain(progress))?.StepBefore ?? progress)],
    };

    /// <summary>New players have to craft their scanner. The client makes them forget how, once they wear it.</summary>
    public Knowledge FirstKnowledge() =>
        new(memory: new SchematicMemory(schematics: schematics.Find(ItemType.Scanner) is { } scanner ? [scanner] : []));

    /// <summary>Nobody can do these quests anywhere else, so players who left the island without finishing them need no more of them.</summary>
    public void Conclude(PlayerEntity player)
    {
        if (player.Inventory.Scanner is null && items.Find(ItemType.Scanner) is { } scanner)
        {
            player.Inventory.PutOn(new ItemStack(scanner));
        }

        player.Knowledge.Memory.Forget(ItemType.Scanner);
        player.Quests = player.Quests.Finish(Quests);
    }
}
