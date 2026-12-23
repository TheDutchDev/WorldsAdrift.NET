using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Inventories;
using WorldsAdrift.Application.World.Placing;
using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Ships;

namespace WorldsAdrift.Application.World.Shipbuilding;

/// <summary>
/// Saves ships as blueprints, and builds them again. Materials stay on the shipyard until they are used or taken back, because a
/// ship can take more than a player can carry.
/// </summary>
public sealed class DraftingOffice(
    GameWorld world,
    WorldStage stage,
    BlueprintEstimator estimator,
    Shipwright shipwright,
    InventoryKeeper keeper,
    PlacedItems placed,
    IWorldEventQueue queue,
    IBlueprintProtocol protocol,
    IBlueprintRepository repository)
    : IEventHandler<BlueprintDue>, IEventHandler<PlaceOccupied>
{
    private const int LongestName = 40;
    private const string NotThere = "Use a shipyard first.";
    private const string NoSuchBlueprint = "That blueprint does not exist.";
    private const string NameTaken = "Choose another name for the blueprint.";
    private const string NotPossible = "That is not possible now.";

    public IReadOnlyList<string> NamesFor(CharacterUid character) => [.. repository.Find(character).All.Select(blueprint => blueprint.Name)];

    public string? Save(PlayerSession session, EntityId shipyard, string name)
    {
        if (Find(session, shipyard) is not { } yard)
        {
            return NotThere;
        }

        return yard.DockedShip is { } ship
            ? ChangeList(session, blueprints => IsProper(name) && blueprints.Add(ShipBlueprint.Of(name.Trim(), ship)), NameTaken)
            : "There is no ship in this shipyard.";
    }

    public string? Rename(PlayerSession session, string name, string newName) =>
        ChangeList(session, blueprints => IsProper(newName) && blueprints.Rename(name, newName.Trim()), NameTaken);

    public string? Delete(PlayerSession session, string name) =>
        ChangeList(session, blueprints => blueprints.Delete(name), NoSuchBlueprint);

    /// <summary>Puts a blueprint on the shipyard, or takes it away.</summary>
    public string? Choose(PlayerSession session, EntityId shipyard, string? name)
    {
        if (Find(session, shipyard) is not { } yard)
        {
            return NotThere;
        }

        BlueprintOrder? order = null;
        if (name is not null)
        {
            if (repository.Find(session.Player.Character.Uid).Find(name) is not { } blueprint)
            {
                return NoSuchBlueprint;
            }

            order = estimator.Estimate(blueprint, yard.Members);
        }

        bool isDone = yard.Load(session.Player, order);
        Show(yard);
        return isDone ? null : NotPossible;
    }

    public string? Change(PlayerSession session, EntityId shipyard, Func<BlueprintOrder, Inventory, bool> change)
    {
        if (Find(session, shipyard) is not { Order: { } order } yard)
        {
            return NotThere;
        }

        bool isDone = change(order, session.Player.Inventory);
        Show(yard);
        keeper.Commit(session);
        placed.Save();
        return isDone ? null : NotPossible;
    }

    public string? Start(PlayerSession session, EntityId shipyard)
    {
        if (Find(session, shipyard) is not { Order: { } order } yard)
        {
            return NotThere;
        }

        if (!order.Start())
        {
            return "Something is still missing for this blueprint.";
        }

        queue.EnqueueAfter(order.TimeToCraft, new BlueprintDue(yard, order));
        Show(yard);
        return null;
    }

    /// <summary>When another ship took the place in the meantime, the materials are still there for the next player.</summary>
    public void Handle(BlueprintDue @event)
    {
        if (stage.Contains(@event.Shipyard) && @event.Shipyard.Order == @event.Order && @event.Order.IsCrafting)
        {
            shipwright.Rebuild(@event.Shipyard, @event.Order.Finish());
            placed.Save();
        }
    }

    /// <summary>Gives back what was left on the shipyard when its blueprint was gone.</summary>
    public void Handle(PlaceOccupied @event)
    {
        if (@event.Place is ShipyardEntity yard && yard.ReturnLeftovers(@event.Session.Player.Inventory))
        {
            keeper.Commit(@event.Session);
            placed.Save();
        }
    }

    private static bool IsProper(string name) => name.Trim().Length is > 0 and <= LongestName;

    private string? ChangeList(PlayerSession session, Predicate<ShipBlueprints> change, string problem)
    {
        CharacterUid character = session.Player.Character.Uid;
        ShipBlueprints blueprints = repository.Find(character);
        if (!change(blueprints))
        {
            return problem;
        }

        repository.Save(character, blueprints);
        return null;
    }

    private void Show(ShipyardEntity shipyard) => stage.Update(shipyard, protocol.Describe(shipyard));

    private ShipyardEntity? Find(PlayerSession session, EntityId shipyard) =>
        world.Find(shipyard) is ShipyardEntity yard && yard.User == session.Player ? yard : null;
}
