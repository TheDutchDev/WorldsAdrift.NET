using System.Numerics;
using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.Ships;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Physics;
using WorldsAdrift.Domain.World.Ships;

namespace WorldsAdrift.Application.World.Shipbuilding;

/// <summary>Puts ships together and takes them apart, and shows the result.</summary>
public sealed class Shipwright(
    WorldStage stage, Occupancy occupancy, IShipProtocol protocol, IShipyardProtocol shipyards, IShipPartCatalog catalog, IEventBus events)
{
    /// <summary>Builds a ship that is nothing but a frame and its decks.</summary>
    public void Build(ShipyardEntity shipyard, ShipFrame frame, ItemStack decking)
    {
        ShipEntity ship = Launch(frame, shipyard.BerthOf(frame.Hull), shipyard.Rotation);
        Dock(ship, shipyard);

        IReadOnlyList<HullDeck> decks = frame.Hull.Decks;
        foreach (HullDeck deck in decks)
        {
            ShipPart part = new(DeckType, Design: null, [decking with { Amount = decking.Amount / decks.Count }]) { Corners = deck.Corners };
            LocalPlace place = new(deck.Centre * Hull.Scale, Quaternion.Identity);
            Install(ship, part, ship, place, place);
        }

        Show(ship);
        events.Publish(new ShipsChanged());
    }

    /// <summary>Builds a ship like one that existed before.</summary>
    public void Rebuild(ShipyardEntity shipyard, StoredShip stored)
    {
        ShipEntity ship = Launch(stored.Frame, shipyard.BerthOf(stored.Frame.Hull), shipyard.Rotation);
        Dock(ship, shipyard);
        Furnish(ship, stored.Parts);
        events.Publish(new ShipsChanged());
    }

    /// <summary>Puts all parts on a new ship.</summary>
    public void Furnish(ShipEntity ship, IReadOnlyList<StoredAttachment> parts)
    {
        List<WorldEntity> installed = [];
        foreach (StoredAttachment part in parts)
        {
            WorldEntity parent = part.Parent is { } index ? installed[index] : ship;
            installed.Add(Install(ship, part.Part, parent, part.OnParent, part.OnShip));
        }

        Show(ship);
    }

    public ShipEntity Launch(ShipFrame frame, WorldPosition position, Quaternion rotation)
    {
        ShipEntity ship = stage.Add(id => new ShipEntity(id, frame, position, rotation));
        events.Publish(new ObstacleChanged(ship, ship.Body));
        return ship;
    }

    public void Dock(ShipEntity ship, ShipyardEntity shipyard)
    {
        if (shipyard.DockShip(ship))
        {
            stage.Update(shipyard, shipyards.Describe(shipyard));
        }
    }

    public void Undock(ShipEntity ship)
    {
        if (ship.Dock is { } shipyard)
        {
            shipyard.ReleaseShip();
            stage.Update(shipyard, shipyards.Describe(shipyard));
            stage.Update(ship, protocol.Describe(ship));
        }
    }

    /// <summary>Removes a shipyard. The ship in it stays where it is.</summary>
    public void Close(ShipyardEntity shipyard)
    {
        if (shipyard.DockedShip is { } ship)
        {
            Undock(ship);
        }

        occupancy.Clear(shipyard);
        stage.Remove(shipyard);
    }

    /// <summary>Adds a new part to a ship. Show the ship when everything is in place.</summary>
    public ShipPartEntity Install(ShipEntity ship, ShipPart part, WorldEntity parent, LocalPlace onParent, LocalPlace onShip) =>
        stage.Add(id =>
        {
            ShipPartEntity entity = part.ToEntity(id, ship.Position, ship.Rotation);
            ship.Attach(entity, parent, onParent, onShip);
            return entity;
        });

    /// <summary>Shows a ship of which several parts have changed.</summary>
    public void Show(ShipEntity ship)
    {
        stage.Update(ship, protocol.Describe(ship));
        stage.Update(ship, protocol.DescribeLoad(ship.PartsOn(ship)));
        foreach (IGrouping<WorldEntity, ShipPartEntity> load in ship.Parts.GroupBy(part => part.Attachment!.Parent).Where(load => load.Key != ship))
        {
            stage.Update(load.Key, protocol.DescribeLoad(load));
        }
    }

    public void Attach(ShipPartEntity part, ShipEntity ship, WorldEntity parent, LocalPlace onParent, LocalPlace onShip)
    {
        Attachment? previous = part.Attachment;
        ship.Attach(part, parent, onParent, onShip);
        events.Publish(new EntityFixed(part));
        Refresh(previous);
        Refresh(part.Attachment);
        stage.Update(part, protocol.Describe(part));
        events.Publish(new ShipsChanged());
    }

    /// <summary>Makes a part loose. It falls from where it is put.</summary>
    public void Drop(ShipPartEntity part, WorldPosition position, Quaternion rotation)
    {
        occupancy.Clear(part);
        Attachment? previous = part.Attachment;
        if (previous is null)
        {
            part.MoveTo(position, rotation, TimeSpan.Zero);
        }
        else
        {
            previous.Ship.Release(part, position, rotation);
        }

        Refresh(previous);
        stage.Update(part, protocol.Describe(part));
        events.Publish(new CameLoose(part.Id, part.Body, BodyMotion.Still(position, rotation)));
        events.Publish(new ShipsChanged());
    }

    /// <summary>Adds a part that is not attached to anything.</summary>
    public void Deliver(ShipPart part, WorldPosition position, Quaternion rotation)
    {
        ShipPartEntity entity = stage.Add(id => part.ToEntity(id, position, rotation));
        events.Publish(new CameLoose(entity.Id, entity.Body, BodyMotion.Still(position, rotation)));
        events.Publish(new ShipsChanged());
    }

    /// <summary>Does what is needed when a part of a ship no longer exists.</summary>
    public void Forget(ShipPartEntity part)
    {
        Attachment? previous = part.Attachment;
        previous?.Ship.Release(part, part.Position, part.Rotation);
        Refresh(previous);
    }

    /// <summary>Removes a part. What stands on it falls down.</summary>
    public void Destroy(ShipPartEntity part)
    {
        DropLoadOf(part);
        occupancy.Clear(part);
        stage.Remove(part);
    }

    /// <summary>Removes a frame. Everything on it falls down.</summary>
    public void Wreck(ShipEntity ship)
    {
        foreach (ShipPartEntity part in ship.Parts.ToArray())
        {
            Drop(part, part.Position, part.Rotation);
        }

        Dismantle(ship);
    }

    public void Dismantle(ShipEntity ship)
    {
        ShipyardEntity? shipyard = ship.Dock;
        shipyard?.ReleaseShip();
        foreach (ShipPartEntity part in ship.Parts.ToArray())
        {
            occupancy.Clear(part);
            stage.Remove(part);
        }

        stage.Remove(ship);
        if (shipyard is not null)
        {
            stage.Update(shipyard, shipyards.Describe(shipyard));
        }

        events.Publish(new ShipsChanged());
    }

    private void DropLoadOf(ShipPartEntity part)
    {
        foreach (ShipPartEntity load in part.Attachment?.Ship.PartsOn(part).ToArray() ?? [])
        {
            DropLoadOf(load);
            Drop(load, load.Position, load.Rotation);
        }
    }

    private ShipPartType DeckType => catalog.Parts.First(part => part.Kind == ShipPartKind.Deck);

    private void Refresh(Attachment? attachment)
    {
        if (attachment is { Ship: { } ship, Parent: { } parent })
        {
            stage.Update(parent, protocol.DescribeLoad(ship.PartsOn(parent)));
            stage.Update(ship, protocol.Describe(ship));
        }
    }
}
