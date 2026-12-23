using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.Ships;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Ships;

namespace WorldsAdrift.Application.World.Questing;

/// <summary>
/// The quests that teach how to build a ship. The client only notices what a player does while it shows that very step, so
/// this finds out which steps were done before.
/// </summary>
public sealed class ShipLessons(GameWorld world, IKnowledgeTree tree)
{
    /// <summary>The node of the knowledge tree that the first quest is about.</summary>
    private const string Shipbuilding = "Shipbuilding";

    /// <summary>In the client: enter the revival chamber. It is the last quest on the island for new players.</summary>
    private const int LeaveHaven = 105;

    /// <summary>In the client: gather knowledge, open the knowledge tree, learn shipbuilding.</summary>
    private const int LearnShipbuilding = 110;
    private const int OpenKnowledgeTree = 1;
    private const int LearnNode = 3;

    /// <summary>In the client: build a shipyard, a frame, an assembly station, a reviver, and then what a ship needs to fly.</summary>
    private const int BuildShip = 111;
    private const int GatherForShipyard = 0;
    private const int BuildFrame = 3;
    private const int GatherForStation = 4;
    private const int BuildReviver = 8;
    private const int RegisterAtReviver = 10;
    private const int EquipShip = 11;

    private static readonly ShipPartKind[] NeededToFly = [ShipPartKind.Core, ShipPartKind.Helm, ShipPartKind.Sail];

    /// <summary>Skips what a player did already, except for a last step in progress: the client celebrates the end of that one itself.</summary>
    public QuestLog Skip(PlayerEntity player)
    {
        QuestLog quests = player.Quests;
        if (!quests.Completed.Contains(LeaveHaven) || quests.IsAt(LearnShipbuilding, LearnNode) || quests.IsAt(BuildShip, EquipShip))
        {
            return quests;
        }

        if (!player.Knowledge.NodeUses.ContainsKey(Shipbuilding))
        {
            return quests.IsRunning(LearnShipbuilding) && CanLearnShipbuilding(player.Knowledge)
                ? quests.Reach(LearnShipbuilding, OpenKnowledgeTree)
                : quests;
        }

        QuestLog rest = quests.Finish([LearnShipbuilding]);
        return HasCompleteShip(player.Character.Uid) ? rest.Finish([BuildShip]) : rest.Reach(BuildShip, NextStepOf(player));
    }

    /// <summary>The client waits for far more knowledge than it asks for and than this costs.</summary>
    private bool CanLearnShipbuilding(Knowledge knowledge) =>
        tree.Find(Shipbuilding) is { } node && knowledge.Points >= node.CostAfter(uses: 0);

    private bool HasCompleteShip(CharacterUid owner) => world.Entities.OfType<ShipEntity>().Any(ship =>
        ship.IsOwnedBy(owner) && NeededToFly.All(kind => HasPart(ship, kind)));

    private int NextStepOf(PlayerEntity player)
    {
        if (world.Entities.OfType<ShipEntity>().Any(ship => ship.IsOwnedBy(player.Character.Uid)))
        {
            return EquipShip;
        }

        ShipyardEntity[] shipyards = [.. world.Entities.OfType<ShipyardEntity>().Where(shipyard => shipyard.IsMember(player))];
        ShipEntity[] ships = [.. shipyards.Select(shipyard => shipyard.DockedShip).OfType<ShipEntity>()];
        return (shipyards, ships) switch
        {
            ([], _) => GatherForShipyard,
            (_, []) => BuildFrame,
            _ when ships.Any(ship => HasPart(ship, ShipPartKind.Reviver)) => RegisterAtReviver,
            _ when ships.Any(ship => ship.Parts.Count > 0) => BuildReviver,
            _ => GatherForStation,
        };
    }

    private static bool HasPart(ShipEntity ship, ShipPartKind kind) => ship.Parts.Any(part => part.Type.Kind == kind);
}
